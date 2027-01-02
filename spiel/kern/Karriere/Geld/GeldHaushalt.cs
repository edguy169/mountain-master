namespace MountainMaster.Kern.Karriere.Geld;

// Wohnen, Leben, Familie, Auto, umziehen und was passiert, wenn das Geld ausgeht (P137, P145, P202, P205, P264)
public sealed partial class Geldthema
{
    partial void VerbindeHaushalt()
    {
        // Erst wenn alle Themen den Neuen kennen, steht fest, was ihm im Monat bleibt
        Faellig("geld/anfang", v => { var g = _geld[v.Wer]; if (!IstSpieler(v.Wer)) JahresfrageHaushalt(v.Wer, g); Rechne(v.Wer, g); NachDerSchule(v.Wer, g); });
        Faellig("geld/schulden", v => ZwoelfMonateSchulden(v.Wer, _geld[v.Wer], v.Zahl));
        Faellig("geld/kredit", v => { var g = _geld[v.Wer]; if (!IstSpieler(v.Wer)) g.Kredite.RemoveAll(k => k.Seit.AddYears(k.Jahre) <= K.Heute); Rechne(v.Wer, g); });
        Faellig("geld/unterhalt", v => { var g = _geld[v.Wer]; if (g.UnterhaltBis <= K.Heute) g.UnterhaltKinder = 0; Rechne(v.Wer, g); });
        Auf<Zusammengekommen>(m => FamilieNeu(m.Wer));
        Auf<Geheiratet>(m => { FamilieNeu(m.Wer); ZeltMitPartner(m.Wer); });
        Auf<Zusammengezogen>(m => { FamilieNeu(m.Wer); FamilieNeu(m.Partner); ZeltMitPartner(m.Wer); });
        Auf<HaushaltGeaendert>(m => FamilieNeu(m.Wer));
        Auf<KindGeboren>(m => FamilieNeu(m.Elternteil));
        Auf<Getrennt>(m => { if (m.Partner == 0 || m.Wer < m.Partner || _geld.Finde(m.Partner) is null) Trennen(m.Wer, m.Partner); });   // beide melden die Trennung, geteilt wird einmal (WM-NACHFIX, 5E N2)
        Auf<FahrtBeginnt>(m => { if (K.SpielerLebt && m.Fahrt.Leute.Contains(K.Spieler)) _geld[K.Spieler].Unterwegs.Add((m.Fahrt.Abreise, null)); });
        Auf<FahrtVorbei>(m => { foreach (int w in m.Fahrt.Leute) if (_geld.Finde(w) is { } g) SpartUnterwegs(w, g, m.Fahrt); });
    }

    partial void KommtHaushalt(Mensch p, Geldstand g)
    {
        var mindestens = R.Mindestens(K.Beziehungen.Kinder(p.Nummer));
        if (mindestens > g.Wohnung) g.Wohnung = mindestens;
        Merke(K.Heute, "geld/anfang", p.Nummer);
    }

    // ---- Was im Monat bleibt ---------------------------------------------------------------------------------------------------------

    private bool HatFamilie(int wer) => K.Beziehungen.HatPartner(wer) || K.Beziehungen.Kinder(wer) > 0;

    /// <summary>Was der Partner zum gemeinsamen Konto beiträgt (P272). Klettert er selbst, führt er sein eigenes Konto und zahlt die Hälfte (Anfrage 38).</summary>
    private double Partnerlohn(int wer) => K.Beziehungen.Partnerarbeit(wer) is { Anteil: > 0, Beruf.Length: > 0 } p ? R.Durchschnittslohn(p.Beruf, Land(wer), K.Heute.Year, 0) * p.Anteil : 0;
    /// <summary>ANNAHME: Ein Kletterpaar hat zwei Konten, und jeder zahlt die Hälfte. Zusammen ist es dasselbe wie eine Haushaltskasse.</summary>
    private double Hausanteil(int wer) => K.Beziehungen.HatPartner(wer) && K.Beziehungen.PartnerNummer(wer) is > 0 and var p && K.Beziehungen.KontoBei(p) == 0 && K.Bestand.Lebt(p) ? .5 : 1;

    private double Wohnkosten(Geldstand g, double land) => (g.Eigen > 0 ? R.Instandhaltung(g.Wohnung) : R.Miete(g.Wohnung)) * land;

    /// <summary>Alles, was im Monat weggeht, ohne Kreditraten.</summary>
    private double Kosten(int wer, Geldstand g, Lebensart a)
    {
        // Wer noch zur Schule geht oder lernt, lebt bei den Eltern
        if (K.Bestand.Alter(wer) < 18) return 0;
        double land = R.Lebenskosten(Land(wer), K.Heute.Year);
        if (K.Beziehungen.KontoBei(wer) != 0) return 0;       // sein Geld läuft über das gemeinsame Konto
        double k = (Wohnkosten(g, land) + R.Leben(a, K.Beziehungen.HatPartner(wer) ? 2 : 1, K.Beziehungen.Kinder(wer)) * land) * Hausanteil(wer) + R.FahrzeugImMonat(g.Fahrzeug);
        if (g.UnterhaltKinder > 0) k += g.UnterhaltKinder * R.D.GetProperty("familie").GetProperty("kind_unterhalt").GetDouble() * land;
        if (g.Alpenverein) k += R.D.GetProperty("rettung").GetProperty("alpenverein_im_jahr").GetDouble() / 12;
        return k;
    }

    private double Einnahmen(int wer, Geldstand g) => (g.GesperrtBis > K.Heute || K.Beziehungen.KontoBei(wer) != 0 || K.Beziehungen.BleibtZuhause(wer) ? 0 : Fuehrlohn(wer) ?? Grundlohn(wer, g)) + Partnerlohn(wer) + KlettergeldImMonat(wer);
    private static int Raten(Geldstand g) => g.Kredite.Sum(k => k.Rate);

    /// <summary>
    /// Wie jemand gerade lebt. Mit Schulden immer sparsam. Von den anderen lebt sparsam, wem Klettern der Lebensinhalt ist, der Rest normal (P79).
    /// ANNAHME: Reicht es für ein normales Leben auf Dauer nicht, leben auch sie sparsam, bevor sie Schulden machen.
    /// </summary>
    private Lebensart WieErLebt(int wer, Geldstand g)
    {
        if (g.SchuldenSeit is not null) return Lebensart.Sparsam;
        if (IstSpieler(wer)) return g.Lebensart;
        return K.Planung.Bedeutung(wer) == Bedeutung.Lebensinhalt || Einnahmen(wer, g) < Kosten(wer, g, Lebensart.Normal) + Raten(g) ? Lebensart.Sparsam : Lebensart.Normal;
    }

    private double Ueberschuss(int wer, Geldstand g) => Einnahmen(wer, g) - Kosten(wer, g, WieErLebt(wer, g)) - Raten(g);
    public int Ueberschuss(int wer) => (int)Math.Round(Ueberschuss(wer, _geld[wer]));

    public Haushaltslage Haushalt(int wer)
    {
        var g = _geld[wer];
        var a = WieErLebt(wer, g);
        double land = R.Lebenskosten(Land(wer), K.Heute.Year);
        return new Haushaltslage(g.Wohnung, g.Eigen > 0, a, g.Fahrzeug, R.Erholung(g.Wohnung, a), R.Verfassung(a, true), R.Verfassung(a, false), (int)Math.Round(Wohnkosten(g, land) * Hausanteil(wer)),
            (int)Math.Round(R.Leben(a, K.Beziehungen.HatPartner(wer) ? 2 : 1, K.Beziehungen.Kinder(wer)) * land * Hausanteil(wer)), R.FahrzeugImMonat(g.Fahrzeug), Raten(g), (int)Math.Round(g.Kredite.Sum(k => Rest(wer, k))), g.SchuldenSeit is not null);
    }

    /// <summary>Alles, was beim Spieler im Monat fällig ist, einzeln gebucht.</summary>
    partial void SpielerKosten(int ich, Geldstand g, int jahr, int monat)
    {
        if (K.Bestand.Alter(ich) < 18) return;
        double land = R.Lebenskosten(Land(ich), jahr);
        int kinder = K.Beziehungen.Kinder(ich);
        bool partner = K.Beziehungen.HatPartner(ich);
        Buche(ich, (int)Math.Round(Partnerlohn(ich)), nameof(Einnahme.Familie));
        foreach (var v in VertraegeVon(ich)) Buche(ich, (int)Math.Round(v.Fixum / 12.0), R.Gib(v.Geber).Art == "firma" ? nameof(Einnahme.Firma) : nameof(Einnahme.Foerderer));
        // Erst die Raten, solange Geld da ist, denn die Bank wartet nicht
        ZahleRaten(ich, g);
        double haus = Hausanteil(ich);
        Buche(ich, -(int)Math.Round(Wohnkosten(g, land) * haus), nameof(Zahlgrund.Wohnen));
        var a = WieErLebt(ich, g);
        Buche(ich, -(int)Math.Round(R.Leben(a, 1, 0) * land * (1 - WochenanteilIm(g, jahr, monat))), nameof(Zahlgrund.Essen));
        if (partner || kinder > 0) Buche(ich, -(int)Math.Round((haus < 1 ? R.Leben(a, 0, kinder) * haus : R.Leben(a, partner ? 1 : 0, kinder)) * land), nameof(Zahlgrund.Familie));
        if (g.UnterhaltKinder > 0) Buche(ich, -(int)Math.Round(g.UnterhaltKinder * R.D.GetProperty("familie").GetProperty("kind_unterhalt").GetDouble() * land), nameof(Zahlgrund.Familie));
        Buche(ich, -R.FahrzeugImMonat(g.Fahrzeug), nameof(Zahlgrund.Fahrzeug));
        if (g.Alpenverein && monat == 12 && g.VereinBezahlt != jahr) { g.VereinBezahlt = jahr; Buche(ich, -R.D.GetProperty("rettung").GetProperty("alpenverein_im_jahr").GetInt32(), nameof(Zahlgrund.Versicherung)); }
        g.Unterwegs.RemoveAll(u => u.Bis < new DateOnly(jahr, monat, 1));
        if (g.LebensartNeu is { } neu) (g.Lebensart, g.LebensartNeu) = (neu, null);
    }

    // ---- Unterwegs isst man aus dem Rucksack (P137) -----------------------------------------------------------------------------------

    /// <summary>Für jede volle Woche am Stück, die in diesem Monat endet, ein Viertel, höchstens der ganze Betrag.</summary>
    private double WochenanteilIm(Geldstand g, int jahr, int monat) => Math.Min(1, .25 * g.Unterwegs.Sum(u => Wochen(u.Von, u.Bis ?? K.Heute, jahr, monat)));
    private static int Wochen(DateOnly von, DateOnly bis, int jahr, int monat)
    {
        int n = 0;
        for (var t = von.AddDays(7); t <= bis; t = t.AddDays(7)) if (t.AddDays(-1) is var ende && ende.Year == jahr && ende.Month == monat) n++;
        return n;
    }

    private void SpartUnterwegs(int wer, Geldstand g, Fahrt f)
    {
        if (IstSpieler(wer)) { int i = g.Unterwegs.FindIndex(u => u.Bis is null); if (i >= 0) g.Unterwegs[i] = (g.Unterwegs[i].Von, K.Heute); return; }
        if (K.Heute.DayNumber - f.Abreise.DayNumber < 7 || K.Bestand.Alter(wer) < 18) return;
        double anteil = 0;
        for (var m = new DateOnly(f.Abreise.Year, f.Abreise.Month, 1); m <= K.Heute; m = m.AddMonths(1)) anteil += Math.Min(1, .25 * Wochen(f.Abreise, K.Heute, m.Year, m.Month));
        Buche(wer, (int)Math.Round(anteil * R.Leben(WieErLebt(wer, g), 1, 0) * R.Lebenskosten(Land(wer), K.Heute.Year)), nameof(Zahlgrund.Essen));
    }

    // ---- Wohnen ----------------------------------------------------------------------------------------------------------------------

    /// <summary>Der Lohn des Partners ist der einer vollen Stelle, dann geht es nicht (P137). Der Partner des Spielers hat einen richtigen Beruf, da kommt es auf den an.</summary>
    private bool ZeltGeht(int wer, Geldstand g) => R.CampingGeht(Beruf(wer)) && K.Beziehungen.Kinder(wer) == 0 && (Partnerlohn(wer) == 0 || Mitbewohner(wer) is > 0 and var p && R.CampingGeht(Beruf(p)));
    private int Mitbewohner(int wer) => IstSpieler(wer) && K.Beziehungen.PartnerNummer(wer) is > 0 and var p && K.Beziehungen.KontoBei(p) == wer ? p : 0;
    /// <summary>Zieht der Partner mit ins Zelt, nimmt er einen Job, den man überall findet (P137, P264).</summary>
    private bool KommtMitInsZelt(int wer)
    {
        if (!K.Beziehungen.HatPartner(wer)) return true; if (!K.Beziehungen.KommtInsZelt(wer)) return false;
        if (Mitbewohner(wer) is > 0 and var p && !R.CampingGeht(Beruf(p))) SetzeBeruf(p, _geld[p], Berufe.Teilzeit11); return true;
    }
    public bool ZeltPunkte(IReadOnlyCollection<string> zuege, double sympathie) => R.Wohnpunkte(zuege, sympathie >= 80, false) >= R.ZeltAb;
    /// <summary>Wer im Zelt lebt und mit jemandem zusammenzieht, der das nicht will, muss raus (P268).</summary>
    private void ZeltMitPartner(int wer)
    {
        if (!IstSpieler(wer) || _geld[wer] is not { Wohnung: Wohnung.Camping } g || KommtMitInsZelt(wer) && ZeltGeht(wer, g)) return;
        int umzug = R.UmzugImOrt(g.Wohnung, R.Lebenskosten(Land(wer), K.Heute.Year));
        Buche(wer, -umzug, nameof(Zahlgrund.Umzug)); SetzeWohnung(wer, g, Wohnung.Klein, 0, false);
        MusstRaus(wer, Wohnung.Klein, umzug);
    }

    /// <summary>Muss der Spieler umziehen, erfährt er es und sucht sich aus, wohin. Vorgeschlagen ist die kleinste Wohnung, die reicht (WM-LÜCKEN C3). Die anderen nehmen sie.</summary>
    private void MusstRaus(int wer, Wohnung mindestens, int umzug)
    {
        if (!IstSpieler(wer) || !K.SpielerLebt) return;
        foreach (var alt in K.Fragen.Offen.Where(f => f.Art == "geld/auszug").ToArray()) K.Fragen.NimmZurueck(alt.Nr);
        double land = R.Lebenskosten(Land(wer), K.Heute.Year);
        var wahl = Enum.GetValues<Wohnung>().Where(w => w >= mindestens && w != Wohnung.Camping).Select(w => "wohnung_" + w.ToString().ToLowerInvariant()).ToArray();
        var werte = Enum.GetValues<Wohnung>().Where(w => w != Wohnung.Camping).Select(w => (w.ToString().ToLowerInvariant(), (object)(int)Math.Round(R.Miete(w) * land))).Append(("umzug", umzug)).ToArray();
        Frage("auszug", wahl, wahl[0], wahl[0], 14, 0, "", werte);
    }

    private void SuchtAus(Karrierefrage f, string wahl)
    {
        int ich = K.Spieler; var g = _geld[ich]; var w = Enum.Parse<Wohnung>(wahl["wohnung_".Length..], true);
        // Den Umzug hat er schon bezahlt
        if (g.Eigen > 0 || w == g.Wohnung || w < R.Mindestens(K.Beziehungen.Kinder(ich))) return;
        SetzeWohnung(ich, g, w, 0, false); Rechne(ich, g);
    }

    public bool MieteWohnung(int wer, Wohnung w)
    {
        var g = _geld[wer];
        if (w == g.Wohnung && g.Eigen == 0 || w < R.Mindestens(K.Beziehungen.Kinder(wer)) || w == Wohnung.Camping && !(R.CampingGeht(Beruf(wer)) && K.Beziehungen.Kinder(wer) == 0 && (!IstSpieler(wer) || KommtMitInsZelt(wer)) && ZeltGeht(wer, g))) return false;
        int kosten = R.UmzugImOrt(g.Wohnung, R.Lebenskosten(Land(wer), K.Heute.Year));
        if (Konto(wer) < kosten) return false;
        Buche(wer, -kosten, nameof(Zahlgrund.Umzug));
        if (g.Eigen > 0) VerkaufeEigenes(wer, g);
        SetzeWohnung(wer, g, w, 0, false);
        return true;
    }

    private void SetzeWohnung(int wer, Geldstand g, Wohnung w, int eigen, bool schulden)
    {
        var alt = g.Wohnung;
        bool warEigen = g.Eigen > 0;
        (g.Wohnung, g.Eigen) = (w, eigen);
        if (alt != w || warEigen != eigen > 0) Melde(new WohnungGewechselt(wer, alt, w, eigen > 0, schulden));
        Rechne(wer, g);
    }

    /// <summary>Was eine Wohnung dort kostet, wo er lebt.</summary>
    private int Preis(int wer, Wohnung w) => (int)Math.Round(R.Kaufpreis(w) * R.Lebenskosten(Land(wer), K.Heute.Year));

    /// <summary>So lange läuft ein Kredit auf eine Wohnung oder ein Haus.</summary>
    private const int KaufJahre = 25;

    public bool KaufeWohnung(int wer, Wohnung w, int kredit)
    {
        var g = _geld[wer];
        int preis = Preis(wer, w);
        if (w == Wohnung.Camping || g.Eigen > 0 || w < R.Mindestens(K.Beziehungen.Kinder(wer)) || kredit < 0 || kredit > preis * R.D.GetProperty("kredit").GetProperty("kauf_hoechstens").GetDouble()) return false;
        // Was man gerade erst kauft, zählt noch nicht als Besitz, die Rate muss also in den Lohn-Teil passen
        if (kredit > 0 && (g.RatenSeit is not null || kredit > LohnTeil(wer, g, KaufJahre))) return false;
        int umzug = R.UmzugImOrt(g.Wohnung, R.Lebenskosten(Land(wer), K.Heute.Year));
        if (Konto(wer) < preis - kredit + umzug) return false;
        if (kredit > 0) { g.Kredite.Add(new Kredit { Betrag = kredit, Jahre = KaufJahre, Rate = R.Rate(kredit, KaufJahre), Seit = K.Heute, Wohnung = true }); Merke(K.Heute.AddYears(KaufJahre), "geld/kredit", wer); Buche(wer, kredit, nameof(Einnahme.Kredit)); }
        Buche(wer, -preis - umzug, nameof(Zahlgrund.Wohnen));
        SetzeWohnung(wer, g, w, preis, false);
        return true;
    }

    public bool VerkaufeWohnung(int wer)
    {
        var g = _geld[wer];
        if (g.Eigen == 0) return false;
        VerkaufeEigenes(wer, g);
        SetzeWohnung(wer, g, Max(Wohnung.Klein, R.Mindestens(K.Beziehungen.Kinder(wer))), 0, false);
        return true;
    }

    private static Wohnung Max(Wohnung a, Wohnung b) => a > b ? a : b;

    /// <summary>95 % vom Preis, der offene Kredit darauf geht davon ab. Danach wohnt er noch nirgends, das setzt der Aufrufer.</summary>
    private void VerkaufeEigenes(int wer, Geldstand g, int ex = 0)
    {
        int erloes = Erloes(wer, g);
        g.Kredite.RemoveAll(k => k.Wohnung);
        g.Eigen = 0;
        Buche(wer, erloes, nameof(Einnahme.Verkauf));
        // Steht nach einer Trennung die Frage noch offen, gehört dem anderen die Hälfte, egal warum verkauft wird
        if (IstSpieler(wer) && K.Fragen.Offen.FirstOrDefault(f => f.Art == "geld/haus_trennung") is { } frage) { ex = int.Parse(frage.Angabe.Split('|')[1], System.Globalization.CultureInfo.InvariantCulture); K.Fragen.NimmZurueck(frage.Nr); }
        else if (ex == 0) return;
        Buche(wer, -(erloes / 2), nameof(Zahlgrund.Familie));
        if (_geld.Finde(ex) is { } e) { Buche(ex, erloes / 2, nameof(Zahlgrund.Familie)); Rechne(ex, e); }
    }

    partial void NachBerufswechsel(int wer, Geldstand g) { if (g.Wohnung == Wohnung.Camping && !ZeltGeht(wer, g)) SetzeWohnung(wer, g, Wohnung.Klein, 0, false); }

    public void SetzeLebensart(int wer, Lebensart a) => _geld[wer].LebensartNeu = a;       // gewechselt wird zum nächsten Monat (P137)
    public Lebensart? LebensartBald(int wer) => _geld[wer] is { LebensartNeu: { } neu } g && neu != g.Lebensart ? neu : null;

    public bool KaufeFahrzeug(int wer, Fahrzeug f)
    {
        var g = _geld[wer];
        if (f == Fahrzeug.Keins || g.Fahrzeug != Fahrzeug.Keins || Konto(wer) < R.Fahrzeugpreis(f)) return false;
        Buche(wer, -R.Fahrzeugpreis(f), nameof(Zahlgrund.Fahrzeug));
        g.Fahrzeug = f;
        Rechne(wer, g);
        return true;
    }

    public bool VerkaufeFahrzeug(int wer)
    {
        var g = _geld[wer];
        if (g.Fahrzeug == Fahrzeug.Keins) return false;
        int erloes = (int)Math.Round(R.Fahrzeugpreis(g.Fahrzeug) * R.FahrzeugVerkauf);
        g.Fahrzeug = Fahrzeug.Keins;
        Buche(wer, erloes, nameof(Einnahme.Verkauf));
        Rechne(wer, g);
        return true;
    }

    // ---- Umziehen in einen anderen Ort (P205) -----------------------------------------------------------------------------------------

    /// <summary>ANNAHME: Über See geht es in ein anderes Land, wenn die Länder auf verschiedenen Erdteilen liegen oder eines eine Insel ist.</summary>
    private bool UeberSee(string a, string b)
    {
        if (a == b) return false;
        static string Erdteil(string land) => land switch
        {
            "USA" or "Kanada" => "Nordamerika", "Argentinien" or "Chile" or "Peru" or "Bolivien" or "Ecuador" or "Kolumbien" => "Südamerika", "Kenia" or "Südafrika" => "Afrika",
            "Australien" or "Neuseeland" or "Japan" or "Großbritannien" => land, "Nepal" or "Indien" or "Pakistan" or "China" or "Kasachstan" or "Kirgistan" or "Südkorea" => "Asien", _ => "Europa",
        };
        return Erdteil(a) != Erdteil(b);
    }

    partial void ZiehtKosten(int wer, Geldstand g, string altesLand, string neuesLand, double km, int fahrpreis)
    {
        bool see = UeberSee(altesLand, neuesLand);
        double strasse = km * 1.3;      // Umweg über Land wie bei jeder Reise (P73)
        int koepfe = 1 + (K.Beziehungen.HatPartner(wer) ? 1 : 0) + K.Beziehungen.Kinder(wer);
        // ANNAHME: Mit dem Zug für 8 M je 100 km, über See mit dem Flugzeug (P73)
        double fahrt = see ? (100 + .15 * Math.Min(km, 6000) + .09 * Math.Max(0, km - 6000)) * R.Flugpreis(K.Heute.Year) : strasse * .08;
        if (fahrpreis > 0) fahrt = fahrpreis;      // Anfrage 30, sonst die eigene Schätzung
        int kosten = R.Umzug(g.Wohnung, strasse, see, R.Lebenskosten(altesLand, K.Heute.Year)) + (int)Math.Round(fahrt * koepfe);
        if (see && g.Fahrzeug != Fahrzeug.Keins) kosten += K.Regeln.Daten["umziehen"].GetProperty("fahrzeug_ueber_see").GetProperty(g.Fahrzeug == Fahrzeug.Motorrad ? "motorrad" : "auto").GetInt32();
        // ANNAHME: Wer wegzieht, verkauft das Eigene. Behalten und weiter Instandhaltung zahlen lohnt sich ohne Miete nicht
        if (g.Eigen > 0) { VerkaufeEigenes(wer, g); SetzeWohnung(wer, g, Max(Wohnung.Klein, R.Mindestens(K.Beziehungen.Kinder(wer))), 0, false); }
        Buche(wer, -kosten, nameof(Zahlgrund.Umzug));
    }

    // ---- Familie ----------------------------------------------------------------------------------------------------------------------

    private void FamilieNeu(int wer)
    {
        if (_geld.Finde(wer) is not { } g) return;
        var mindestens = R.Mindestens(K.Beziehungen.Kinder(wer));
        // Raus aus dem Zelt, wenn ein Kind kommt, und in die größere Wohnung (P137, P268). Beim Spieler geht der Umzug zur Not auf Schulden
        if (g.Wohnung < mindestens)
        {
            int umzug = R.UmzugImOrt(g.Wohnung, R.Lebenskosten(Land(wer), K.Heute.Year));
            Buche(wer, -umzug, nameof(Zahlgrund.Umzug));
            if (g.Eigen > 0) VerkaufeEigenes(wer, g);
            SetzeWohnung(wer, g, mindestens, 0, false);
            MusstRaus(wer, mindestens, umzug);
        }
        Rechne(wer, g);
    }

    /// <summary>
    /// Konto und Schulden werden halbiert, das Eigene wird verkauft und der Erlös geteilt (P202). Ausrüstung und Expeditionsgeld behält jeder.
    /// Gehört das Eigene dem Spieler, sagt er, ob er es behält und die Hälfte auszahlt oder verkauft (WM-LÜCKEN F7).
    /// </summary>
    private void Trennen(int wer, int partner)
    {
        if (_geld.Finde(wer) is not { } g) return;
        int ich = K.SpielerLebt && (wer == K.Spieler || partner == K.Spieler) ? K.Spieler : 0;
        bool fragen = ich != 0 && _geld.Finde(ich) is { Eigen: > 0 };
        if (g.Eigen > 0 && !(fragen && wer == ich)) { VerkaufeEigenes(wer, g); SetzeWohnung(wer, g, Wohnung.Klein, 0, false); }
        if (partner != 0 && _geld.Finde(partner) is { } p)
        {
            if (p.Eigen > 0 && !(fragen && partner == ich)) { VerkaufeEigenes(partner, p); SetzeWohnung(partner, p, Wohnung.Klein, 0, false); }
            int zusammen = Kontostand(g) + Kontostand(p);
            Buche(wer, zusammen / 2 - Kontostand(g), nameof(Zahlgrund.Familie));
            Buche(partner, zusammen - zusammen / 2 - Kontostand(p), nameof(Zahlgrund.Familie));
            Rechne(partner, p);
        }
        else Buche(wer, -Kontostand(g) / 2, nameof(Zahlgrund.Familie));
        // Beide schulden danach zusammen genauso viel wie vorher (RED3-C, C1). Klettert der Partner nicht, nimmt er seine Hälfte mit
        var (meine, seine) = (g.Kredite.ToArray(), partner != 0 ? _geld.Finde(partner) : null);
        var vomPartner = seine?.Kredite.ToArray() ?? Array.Empty<Kredit>();
        // Der Kredit auf das Eigene, über das er noch entscheidet, bleibt bei ihm
        if (fragen) { if (wer == ich) meine = meine.Where(k => !k.Wohnung).ToArray(); else vomPartner = vomPartner.Where(k => !k.Wohnung).ToArray(); }
        foreach (var k in meine) { var h = Halbiert(wer, k); if (seine is not null) { seine.Kredite.Add(h); if (h.Seit.AddYears(h.Jahre) > K.Heute) Merke(h.Seit.AddYears(h.Jahre), "geld/kredit", partner); } }
        foreach (var k in vomPartner) { var h = Halbiert(partner, k); g.Kredite.Add(h); if (h.Seit.AddYears(h.Jahre) > K.Heute) Merke(h.Seit.AddYears(h.Jahre), "geld/kredit", wer); }
        if (seine is not null) Rechne(partner, seine);
        Rechne(wer, g);
        if (fragen) FragtNachHaus(ich, ich == wer ? partner : wer);
    }

    /// <summary>Was ein Verkauf jetzt bringt, der offene Kredit auf das Eigene ist schon abgezogen.</summary>
    private int Erloes(int wer, Geldstand g) => (int)Math.Round(g.Eigen * R.VerkaufAnteil - g.Kredite.Where(k => k.Wohnung).Sum(k => (double)Rest(wer, k)));

    /// <summary>ANNAHME: Wer behält, zahlt genau das, was der andere bei einem Verkauf bekommen hätte. Reicht das Konto nicht, geht es auf Kredit, wenn die Bank ihn gibt.</summary>
    private void FragtNachHaus(int ich, int ex)
    {
        var g = _geld[ich]; int haelfte = Math.Max(0, Erloes(ich, g) / 2), fehlt = haelfte - Math.Max(0, Konto(ich));
        var wahl = new List<string> { "haus_verkaufen" };
        if (fehlt <= 0) wahl.Add("haus_behalten");
        else if (Kreditrahmen(ich).LastOrDefault() is { } a && fehlt <= a.Hoechstens) wahl.Add("haus_kredit");
        Frage("haus_trennung", wahl.ToArray(), "haus_verkaufen", "haus_verkaufen", 30, haelfte, ex.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ("haelfte", haelfte), ("anteil", Erloes(ich, g) - Erloes(ich, g) / 2), ("kredit", Math.Max(0, fehlt)), ("rate", fehlt > 0 ? R.Rate(fehlt, Kreditrahmen(ich).LastOrDefault()?.Jahre ?? 1) : 0), ("wer", ex > 0 && K.Bestand.Finde(ex) is { } e ? e.Name : ""));
    }

    private void Haus(Karrierefrage f, string wahl)
    {
        int ich = K.Spieler; var g = _geld[ich]; if (g.Eigen == 0) return;
        foreach (var doppelt in K.Fragen.Offen.Where(q => q.Art == f.Art && q.Nr != f.Nr && q.Angabe.Split('|')[1] == f.Angabe.Split('|')[1]).ToArray()) K.Fragen.NimmZurueck(doppelt.Nr);      // alte Spielstände haben sie zweimal
        int haelfte = (int)f.Zahl, ex = int.Parse(f.Angabe.Split('|')[1], System.Globalization.CultureInfo.InvariantCulture), fehlt = haelfte - Math.Max(0, Konto(ich));
        bool behalten = wahl != "haus_verkaufen" && (fehlt <= 0 || Kreditrahmen(ich).LastOrDefault() is { } a && NimmKredit(ich, fehlt, a.Jahre));
        if (behalten) { Buche(ich, -haelfte, nameof(Zahlgrund.Familie)); if (_geld.Finde(ex) is { } e) { Buche(ex, haelfte, nameof(Zahlgrund.Familie)); Rechne(ex, e); } Rechne(ich, g); return; }
        VerkaufeEigenes(ich, g, ex);
        SetzeWohnung(ich, g, Max(Wohnung.Klein, R.Mindestens(K.Beziehungen.Kinder(ich))), 0, false); Rechne(ich, g);
    }

    /// <summary>Lässt die eine Hälfte stehen und gibt die andere.</summary>
    private Kredit Halbiert(int wer, Kredit k)
    {
        k.Bezahlt = Abbezahlt(wer, k);
        var h = new Kredit { Betrag = k.Betrag / 2, Jahre = k.Jahre, Seit = k.Seit, BesitzTeil = k.BesitzTeil / 2, Bezahlt = k.Bezahlt, Wohnung = k.Wohnung };
        (k.Betrag, k.BesitzTeil) = (k.Betrag - h.Betrag, k.BesitzTeil - h.BesitzTeil);
        (k.Rate, h.Rate) = (R.Rate(k.Betrag, k.Jahre), R.Rate(h.Betrag, h.Jahre));
        return h;
    }

    public void SetzeUnterhalt(int wer, int kinder, DateOnly bis)
    {
        var g = _geld[wer];
        (g.UnterhaltKinder, g.UnterhaltBis) = (kinder, bis);
        if (kinder > 0) Merke(bis, "geld/unterhalt", wer);
        Rechne(wer, g);
    }

    /// <param name="fuersHaus">Der Partner will kaufen. Dann zählt, was in zwölf Monaten dafür liegen blieb, mit zum Leben (Konzept: Was zählt als Leben, WM-FUNDE K C29). ANNAHME: was im Monat regelmäßig übrig ist, höchstens was nach den Buchungen ohne Kredite wirklich liegen blieb.</param>
    public int FehltAmLeben(int wer, IReadOnlyCollection<string> zuege, double sympathie, bool fuersHaus = false)
    {
        var g = _geld[wer];
        double land = R.Lebenskosten(Land(wer), K.Heute.Year), lohn = (Grundlohn(wer, g) + Partnerlohn(wer)) / land;       // alles im Verhältnis, das Land kürzt sich nur beim Leben heraus
        var a = WieErLebt(wer, g);
        var ab = K.Heute.AddMonths(-12); double sparen = fuersHaus && g.Eigen == 0 ? Math.Max(0, Math.Min(Ueberschuss(wer), Buchungen(wer).Where(b => b.Tag > ab && b.Was != nameof(Einnahme.Kredit)).Sum(b => b.Betrag) / 12.0)) / land : 0;
        return R.FehlendeStufen(R.Wohnpunkte(zuege, sympathie >= 80, g.Eigen > 0),
            R.IstAnteil(lohn, g.Wohnung, a, R.LebtLieber(zuege), K.Beziehungen.Kinder(wer), R.FahrzeugImMonat(g.Fahrzeug) / land, g.Eigen > 0, g.Kredite.Where(k => k.Wohnung).Sum(k => k.Rate) / land, sparen), g.Wohnung, a);
    }

    // ---- Wenn das Geld ausgeht (P79, P138) --------------------------------------------------------------------------------------------

    partial void SchuldenBeginnen(int wer) => Merke(K.Heute.AddMonths(R.D.GetProperty("wohnen").GetProperty("stufe_runter_nach_monaten").GetInt32()), "geld/schulden", wer, K.Heute.DayNumber);

    private void ZwoelfMonateSchulden(int wer, Geldstand g, long seit)
    {
        if (g.SchuldenSeit?.DayNumber != seit) return;      // zwischendurch war das Konto wieder im Plus
        if (Kontostand(g) >= 0) { Rechne(wer, g); return; }
        // Zuerst das Auto, wenn Raten offen sind, dann eine Wohnstufe tiefer. Die kleine Wohnung verliert man nie
        if (g.Fahrzeug != Fahrzeug.Keins && g.Kredite.Count > 0) { VerkaufeFahrzeug(wer); if (IstSpieler(wer) && K.SpielerLebt) Sage("auto_weg"); }
        else if (g.Wohnung > Wohnung.Klein)
        {
            var runter = g.Wohnung - 1;
            if (g.Eigen > 0) VerkaufeEigenes(wer, g);
            SetzeWohnung(wer, g, runter, 0, true);
        }
        if (g.SchuldenSeit?.DayNumber == seit) Merke(K.Heute.AddMonths(12), "geld/schulden", wer, seit);
    }

    // ---- Was die anderen einmal im Jahr am Wohnen ändern (P268, P264) ------------------------------------------------------------------

    partial void JahresfrageHaushalt(int wer, Geldstand g)
    {
        if (K.Bestand.Alter(wer) < 18) return;
        var k = Wer(wer);
        int kinder = K.Beziehungen.Kinder(wer);
        bool partner = K.Beziehungen.HatPartner(wer);
        var mindestens = R.Mindestens(kinder);
        double land = R.Lebenskosten(Land(wer), K.Heute.Year);
        if (g.Eigen == 0)
        {
            // Ins Zelt zieht nur der echte Aussteiger (P321)
            bool zelt = ZeltGeht(wer, g) && !partner && R.Kletterpunkte(k) >= 3 && !R.Staatsland(Land(wer), K.Heute.Year);
            // Ist Geld da, mieten sich Ehrgeizige, Wetteifernde, Stolze und Disziplinierte wieder etwas. ANNAHME: ab einem Jahr Miete und Leben auf dem Konto
            if (zelt && R.Zahl(k, new[] { "ehrgeizig", "wetteifernd", "stolz", "diszipliniert" }) > 0 && Konto(wer) > 12 * (R.Miete(Wohnung.Klein) + R.Leben(Lebensart.Sparsam, 1, 0)) * land) zelt = false;
            var neu = zelt ? Wohnung.Camping : Max(Wohnung.Klein, mindestens);
            if (neu != g.Wohnung && Konto(wer) >= R.UmzugImOrt(g.Wohnung, land)) { Buche(wer, -R.UmzugImOrt(g.Wohnung, land), nameof(Zahlgrund.Umzug)); SetzeWohnung(wer, g, neu, 0, false); }
            // Wer häuslich mit jemandem lebt, kauft, sobald die Anzahlung da ist (P264). ANNAHME: Rund 65 % der Paare, aber nicht, wem Klettern der Lebensinhalt ist
            if (partner && g.SchuldenSeit is null && K.Planung.Bedeutung(wer) != Bedeutung.Lebensinhalt && Fest("haeuslich", wer) < .65 && KannKaufen(wer) is { } w) KaufeWohnung(wer, w, BesterKredit(wer, g, w));
        }
        else if (g.Wohnung < mindestens) FamilieNeu(wer);
        // ANNAHME: Ein kleines Auto kauft sich, wer das Dreifache davon auf dem Konto hat
        if (g.Fahrzeug == Fahrzeug.Keins && Konto(wer) >= 3 * R.Fahrzeugpreis(Fahrzeug.KleinesAuto) && Ueberschuss(wer, g) > R.FahrzeugImMonat(Fahrzeug.KleinesAuto)) KaufeFahrzeug(wer, Fahrzeug.KleinesAuto);
        if (!g.Alpenverein && Konto(wer) > 500 && SichertSichAb(k) && InDenAlpen(Land(wer))) g.Alpenverein = true;
    }
}
