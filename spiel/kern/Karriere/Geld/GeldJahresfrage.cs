namespace MountainMaster.Kern.Karriere.Geld;

// Einmal im Jahr, am Geburtstag, fragt sich jeder, ob es mit Beruf und Wohnen noch passt (P228, P268, P271, P320, P343)
public sealed partial class Geldthema
{
    private void Jahresfrage(int wer)
    {
        var g = _geld[wer];
        if (!IstSpieler(wer)) Rechne(wer, g);
        // Das Klettergeld eines Jahres: was einzeln kam und was regelmäßig kommt
        (g.KletterJahr, g.KletterNeu) = (g.KletterNeu + (int)Math.Round(12 * KlettergeldImMonat(wer)), 0);
        g.ProfiJahre = g.KletterJahr > 0 && g.KletterJahr >= SollZumLeben(wer, g) ? g.ProfiJahre + 1 : 0;
        Fuehrerrisiko(wer);
        if (IstSpieler(wer)) { JahresfrageSpieler(); return; }        // seine Figur sagt nur ihre Meinung
        if (g.WillFuehren && g.Beruf != Berufe.Bergfuehrer && DarfBeruf(wer, Berufe.Bergfuehrer) == Berufshindernis.Keins) SetzeBeruf(wer, g, Berufe.Bergfuehrer);
        else if (Rat(wer) is { } rat) Folge(wer, g, rat);
        JahresfrageHaushalt(wer, g);
        Rechne(wer, g);
    }
    partial void JahresfrageHaushalt(int wer, Geldstand g);

    private void Folge(int wer, Geldstand g, Berufsrat rat) { g.Wartet = ""; SetzeBeruf(wer, g, rat.Beruf); }

    public int Klettergeld(int wer) { var g = _geld[wer]; return Math.Max(g.KletterJahr, g.KletterNeu + (int)Math.Round(12 * KlettergeldImMonat(wer))); }

    /// <summary>
    /// Was regelmäßig vom Klettern kommt: das Fixum aus Verträgen und der eigene Name.
    /// Werbung und Vorträge ohne neue Geschichte sagt Thema 7, denn das hängt vom Charakter ab (P293). Beim Spieler kommt beides einzeln.
    /// </summary>
    private double KlettergeldImMonat(int wer) => FixumImMonat(wer) + (IstSpieler(wer) ? 0 : NameBringtGeld ? NameBringt(K.Ruhm.Ruhm(wer)) / 12 : K.Ruhm.NameImMonat(wer));
    private bool NameBringtGeld => R.D.GetProperty("annahmen_werte").GetProperty("name_bringt_geld_bis_thema_ruhm").GetBoolean();
    public static double NameBringt(double ruhm) => ruhm < 300 ? 0 : 10 * ruhm + 40 * 10 * ruhm / 60;

    /// <summary>So viel Klettergeld im Jahr müsste es sein, damit er davon lebt (P271).</summary>
    private double SollZumLeben(int wer, Geldstand g) => K.Planung.Bedeutung(wer) switch
    {
        Bedeutung.Hobby => 12 * (Berufe.OhneDienst(g.Beruf) ? Kosten(wer, g, Lebensart.Normal) : Grundlohn(wer, g)),
        Bedeutung.SehrWichtig => 12 * Kosten(wer, g, Lebensart.Normal),
        _ => 12 * Kosten(wer, g, Lebensart.Sparsam),
    };

    /// <summary>So viele Jahre hintereinander muss es reichen: ein Jahr beim Lebensinhalt, sonst zwei, dazu der Charakter, aber nie weniger als eins (P271).</summary>
    public int JahreBisProfi(Kletterer k, Bedeutung b)
    {
        var p = K.Regeln.Daten["bedeutung_des_kletterns"].GetProperty("profi_werden");
        int n = p.GetProperty("jahre_hintereinander").GetProperty(b switch { Bedeutung.Hobby => "hobby", Bedeutung.SehrWichtig => "sehr_wichtig", _ => "lebensinhalt" }).GetInt32();
        if (R.Zahl(k, Geldregeln.Menge(p.GetProperty("ein_jahr_mehr"))) > 0) n++;
        if (R.Zahl(k, Geldregeln.Menge(p.GetProperty("ein_jahr_weniger"))) > 0) n--;
        return Math.Max(p.GetProperty("mindestens_jahre").GetInt32(), n);
    }

    private bool ReichtZumLeben(int wer, Geldstand g) => IstSpieler(wer) || g.Beruf == Berufe.Profi || g.ProfiJahre >= JahreBisProfi(Wer(wer), K.Planung.Bedeutung(wer));

    public Berufsrat? Rat(int wer)
    {
        var g = _geld[wer];
        string b = Beruf(wer);
        if (b is Berufe.Staat or Berufe.Reich or Berufe.Student or Berufe.Lehre || K.Bestand.Alter(wer) is < 18 or > 65 || g.Wartet.Length > 0) return null;
        var wichtig = K.Planung.Bedeutung(wer);
        if (b is Berufe.Profi or Berufe.Arbeitslos)
        {
            // Zurück in den Job, wenn das Geld kein halbes Jahr mehr reicht (P271)
            double kosten = Kosten(wer, g, wichtig == Bedeutung.Lebensinhalt ? Lebensart.Sparsam : Lebensart.Normal), einnahmen = b == Berufe.Profi ? KlettergeldImMonat(wer) + g.KletterNeu / 12.0 : 0;
            int monate = K.Regeln.Daten["bedeutung_des_kletterns"].GetProperty("profi_werden").GetProperty("zurueck_in_den_job_wenn_geld_reicht_unter_monaten").GetInt32();
            return Konto(wer) + 6 * einnahmen < kosten * monate ? new Berufsrat(SucheArbeit(wer, g), Berufsgrund.GeldReichtNicht) : null;
        }
        if (g.ProfiJahre >= JahreBisProfi(Wer(wer), wichtig)) return new Berufsrat(Berufe.Profi, Berufsgrund.VomKletternLeben);
        if (b != Berufe.Bergfuehrer && DarfBeruf(wer, Berufe.Bergfuehrer) == Berufshindernis.Keins)
        {
            // Mit Partner oder Kindern muss das Geld danach noch reichen (P264, P320)
            string land = Land(wer);
            double fuehrer = R.Durchschnittslohn(Berufe.Bergfuehrer, land, K.Heute.Year, K.Ruhm.Lebenswerk(wer));
            bool reicht = !HatFamilie(wer) || fuehrer + Partnerlohn(wer) >= Kosten(wer, g, Lebensart.Sparsam);
            if (reicht && (wichtig == Bedeutung.Lebensinhalt || fuehrer >= Grundlohn(wer, g))) return new Berufsrat(Berufe.Bergfuehrer, Berufsgrund.Bergfuehrer);
        }
        // Wer Schulden hat und Teilzeit arbeitet, geht zuerst zurück in den gelernten Beruf oder in eine volle Stelle (WM-FUNDE V F9)
        if (Konto(wer) < 0 && Berufe.Teilzeittage(b) > 0 && g.BerufSeit.AddMonths(12) <= K.Heute)
        {
            string voll = g.Gelernt.AsEnumerable().Reverse().Concat(new[] { Berufe.Fabrik, Berufe.Bau, Berufe.Hilfsarbeit }).First(x => x == b || DarfBeruf(wer, x) == Berufshindernis.Keins);
            if (voll != b) return new Berufsrat(voll, Berufsgrund.GeldReichtNicht);
        }
        if (wichtig == Bedeutung.Lebensinhalt && b != Berufe.Bergfuehrer && Konto(wer) >= 0)
        {
            string neu = MeisteFreieTage(wer, g);
            int lohnt = R.D.GetProperty("annahmen_werte").GetProperty("wechsel_lohnt_ab_freien_tagen").GetInt32();
            if (neu != b && FreieTage(neu, Land(wer)) >= FreieTage(b, Land(wer)) + lohnt && !(Berufe.Teilzeittage(b) > 0 && g.BerufSeit.AddMonths(12) > K.Heute)) return new Berufsrat(neu, Berufsgrund.MehrFreieTage);
        }
        return null;
    }

    private static readonly string[] OhneVoraussetzung = { Berufe.Hilfsarbeit, Berufe.Fabrik, Berufe.Teilzeit16, Berufe.Teilzeit11, Berufe.Teilzeit5, Berufe.Bau, Berufe.Ski, Berufe.Wald };

    /// <summary>Freie Tage im Jahr mit Urlaub (P268). Führungstage zählen beim Bergführer als Klettertage (P320).</summary>
    public int FreieTage(string beruf, string land) => beruf switch
    {
        Berufe.Bergfuehrer or Berufe.Profi or Berufe.Arbeitslos or Berufe.Reich => 365,
        Berufe.Ski or Berufe.Wald => 365 - 26 * R.Saisonmonate(beruf),
        Berufe.Bau => 365 - (int)(21.7 * R.Saisonmonate(beruf)),
        Berufe.Lehrer => 104 + 36,
        _ when Berufe.Teilzeittage(beruf) is > 0 and var n => 365 - 12 * n,
        _ => 104 + (int)Math.Round(R.Urlaubstage(land, K.Heute.Year) * R.Urlaubsanteil(beruf)),
    };

    /// <summary>
    /// Die meisten Klettertage, solange das Leben bezahlt ist und er für seine Touren sparen kann (P268, P321).
    /// ANNAHME: Wer vor allem Fels klettert, braucht 700 M im Jahr, alle anderen 1.900 M, also dazu alle drei Jahre eine kleine Expedition (P162).
    /// </summary>
    private string MeisteFreieTage(int wer, Geldstand g)
    {
        var s = R.D.GetProperty("annahmen_werte").GetProperty("sparziel_im_jahr");
        var k = Wer(wer);
        double sparen = s.GetProperty(k.Schwerpunkt == Schwerpunkt.FelsBigWall || R.Hat(k, "nur fels") ? "fels" : "hoch").GetDouble();
        string land = Land(wer), bester = g.Beruf;
        int tage = -1;
        foreach (string b in OhneVoraussetzung.Append(g.Beruf))
        {
            if (b != g.Beruf && DarfBeruf(wer, b) != Berufshindernis.Keins) continue;
            double bleibt = 12 * (R.Durchschnittslohn(b, land, K.Heute.Year, 0) + Partnerlohn(wer) - Kosten(wer, g, Lebensart.Sparsam));
            if (bleibt < sparen) continue;
            int t = FreieTage(b, land);
            if (t > tage) (bester, tage) = (b, t);
        }
        return bester;
    }

    /// <summary>Womit jemand Geld verdient, der gerade nichts hat: am liebsten als Bergführer, sonst mit dem, was am besten zahlt (P228, P270).</summary>
    private string SucheArbeit(int wer, Geldstand g)
    {
        if (DarfBeruf(wer, Berufe.Bergfuehrer) == Berufshindernis.Keins) return Berufe.Bergfuehrer;
        string land = Land(wer);
        return g.Gelernt.Concat(OhneVoraussetzung).Where(b => DarfBeruf(wer, b) == Berufshindernis.Keins).MaxBy(b => R.Durchschnittslohn(b, land, K.Heute.Year, 0)) ?? Berufe.Hilfsarbeit;
    }

    public bool BerufVerbautTour(int wer, bool fehltZeit)
    {
        var g = _geld[wer];
        var wichtig = K.Planung.Bedeutung(wer);
        string b = Beruf(wer);
        if (wichtig == Bedeutung.Hobby || IstSpieler(wer) || Berufe.OhneDienst(b) || b == Berufe.Student || K.Bestand.Alter(wer) < 18) return false;
        string land = Land(wer);
        string? neu;
        if (!fehltZeit)     // Fehlt das Geld, sucht er sich etwas, das besser zahlt, meistens Saisonarbeit oder Bau
            neu = OhneVoraussetzung.Append(Berufe.Bergfuehrer).Where(x => DarfBeruf(wer, x) == Berufshindernis.Keins).MaxBy(x => R.Durchschnittslohn(x, land, K.Heute.Year, K.Ruhm.Lebenswerk(wer))) is { } x && R.Durchschnittslohn(x, land, K.Heute.Year, K.Ruhm.Lebenswerk(wer)) > Grundlohn(wer, g) ? x : null;
        else if (b == Berufe.Bergfuehrer) neu = null;
        else if (DarfBeruf(wer, Berufe.Bergfuehrer) == Berufshindernis.Keins) neu = Berufe.Bergfuehrer;
        else neu = Berufe.Saison(b) || Berufe.Teilzeittage(b) > 0 ? null : new[] { Berufe.Ski, Berufe.Wald, Berufe.Bau, Berufe.Teilzeit11 }.First(x => DarfBeruf(wer, x) == Berufshindernis.Keins);
        if (neu is null || neu == b) return false;
        if (HatFamilie(wer) && R.Durchschnittslohn(neu, land, K.Heute.Year, K.Ruhm.Lebenswerk(wer)) + Partnerlohn(wer) < Kosten(wer, g, Lebensart.Sparsam)) return false;     // mit Familie muss es noch zum Leben reichen
        SetzeBeruf(wer, g, neu);
        return true;
    }

    /// <summary>Das Konto ist leer und im Monat bleibt nichts übrig. Wer keine Arbeit hat, sucht sich sofort eine.</summary>
    private void BeiGeldmangel(int wer, Geldstand g)
    {
        if (!IstSpieler(wer) && Rat(wer) is { Grund: Berufsgrund.GeldReichtNicht } rat) Folge(wer, g, rat);
    }
}
