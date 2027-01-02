namespace MountainMaster.Kern.Karriere.Geld;

// Berufe: wer welchen hat, wechseln, lernen, Lohn (P79, P159, P160, P205, P228, P300)
public sealed partial class Geldthema
{
    private void VerbindeBeruf()
    {
        K.Kalender.Biete("arbeit", SpielerFuehrt);
        Faellig("geld/stelle", v =>
        {
            var g = _geld[v.Wer];
            if (g.Wartet != v.Angabe) return;
            g.Wartet = "";
            SetzeBeruf(v.Wer, g, v.Angabe); if (IstSpieler(v.Wer) && K.SpielerLebt) Sage("neue_stelle", ("beruf", v.Angabe));
        });
        Faellig("geld/gesperrt", v => { var g = _geld[v.Wer]; if (g.GesperrtBis <= K.Heute) g.GesperrtBis = null; Rechne(v.Wer, g); });
        Faellig("geld/fertig", v =>
        {
            var g = _geld[v.Wer];
            if (g.Lernt.Length == 0) return;
            if (g.LerntBis > K.Heute) { Merke(g.LerntBis, "geld/fertig", v.Wer); return; }
            string neu = g.Lernt;
            MerkeLohn(v.Wer, g);
            g.Lernt = ""; g.Nebenjob = 0; g.PauseBis = null;
            if (R.Studienjahre(neu) > 0 || Geldregeln.BrauchtLehre(neu)) g.Gelernt.Add(neu);
            if (!Ausgelernt(v.Wer, neu)) SetzeBeruf(v.Wer, g, neu);
        });
        Auf<Umgezogen>(m => { if (_geld.Finde(m.Wer) is { } g) Zieht(m.Wer, g, m.Von, m.Nach, m.NichtsDabei); });
    }

    // ---- Am Anfang ------------------------------------------------------------------------------------------------------------------

    private void ErsterBeruf(Mensch p, Geldstand g)
    {
        var k = p.Kletterer;
        int alter = k.Alter(K.Heute), jahr = K.Heute.Year;
        string beruf;
        // Vorgefertigte, Legenden, Organisatoren und Gäste bringen ihren Beruf mit (Anfrage 31)
        if (K.Leute.Berufsvorgabe(p.Nummer) is { Length: > 0 } fest) beruf = fest;
        else if (K.Regeln.Figuren.TryGetValue(p.Name, out var f)) beruf = f.GetProperty("job_id").GetString()!;
        // Wer Expeditionen organisiert, hat einen gut bezahlten Beruf (P152). Reich ist jeder Zehnte
        else if (p.Art is Personenart.Organisator or Personenart.Gast or Personenart.Legende) beruf = Wuerfel.Choices(new[] { Berufe.Arzt, Berufe.Anwalt, Berufe.Ingenieur, Berufe.Buero, Berufe.Reich }, new double[] { 30, 20, 20, 20, 10 })[0];
        else if (p.Art is Personenart.Hochtraeger or Personenart.Angehoeriger) beruf = Berufe.Hilfsarbeit;      // ANNAHME: zuhause Hilfsarbeit, bis P165 mehr sagt
        else
        {
            var (gruppen, gewicht) = R.Berufswuerfel(k, jahr);
            beruf = AusGruppe(Wuerfel.Choices(gruppen, gewicht)[0], k, jahr);
        }
        // ANNAHME: Wer als Student in die Welt kommt, studiert auf Lehrer, sonst käme er nie zu einem Beruf. Ist er dafür schon zu alt, hat er noch ein Jahr
        if (beruf == Berufe.Student)
        {
            Studiert(p.Nummer, g, alter);
            (g.Beruf, g.BerufSeit) = (beruf, K.Heute == Karriereangaben.Beginn ? K.Heute.AddYears(-1) : K.Heute);
            return;
        }
        // Zu jung für seinen Beruf heißt, er lernt oder studiert noch (P159)
        int fertig = R.FertigMit(beruf);
        if (alter < fertig)
        {
            g.Lernt = beruf;
            g.LerntBis = Bestand.NaechsterGeburtstag(k.Geburtstag, K.Heute.AddDays(1)).AddYears(fertig - alter - 1);
            Merke(g.LerntBis, "geld/fertig", p.Nummer);
            beruf = Geldregeln.BrauchtLehre(beruf) ? Berufe.Lehre : Berufe.Student;
            // ANNAHME: Studenten arbeiten nebenbei elf Tage im Monat, sonst hätten sie gar kein Geld (P79: nebenher geht einfache Arbeit in Teilzeit)
            if (beruf == Berufe.Student && alter >= 18) g.Nebenjob = 11;
        }
        else if (fertig > 0) g.Gelernt.Add(beruf);
        if (Geldregeln.BrauchtLehre(beruf) || beruf == Berufe.Lehre) g.Abitur = false;
        if (beruf == Berufe.Bergfuehrer && !K.Regeln.Figuren.ContainsKey(p.Name) && !DarfFuehren(p.Nummer))
        {
            g.WillFuehren = true;       // bis dahin Saisonarbeit (P159)
            beruf = Saisonstelle(k.Heimat, jahr);
        }
        g.Beruf = beruf;
        // Wer am Anfang schon da ist, hat die Stelle länger und damit vollen Urlaub. Wer später dazukommt, ist neu
        g.BerufSeit = K.Heute == Karriereangaben.Beginn ? K.Heute.AddYears(-1) : K.Heute;
    }

    private void Studiert(int wer, Geldstand g, int alter)
    {
        Beginne(wer, g, Berufe.Lehrer, Math.Max(1, R.FertigMit(Berufe.Lehrer) - alter));
        if (alter >= 18) g.Nebenjob = 11;
    }

    private string AusGruppe(string gruppe, Kletterer k, int jahr) => gruppe switch
    {
        // ANNAHME: Hilfsarbeit und Fabrik gleich oft, bei Teilzeit alle drei Längen gleich oft
        "Hilfsarbeit" => Wuerfel.Choice(new[] { Berufe.Hilfsarbeit, Berufe.Fabrik }),
        "Teilzeit" => Wuerfel.Choice(new[] { Berufe.Teilzeit5, Berufe.Teilzeit11, Berufe.Teilzeit16 }),
        "Saisonarbeit" => Saisonstelle(k.Heimat, jahr),
        "Büro" => Berufe.Buero, "Handwerk" => Berufe.Handwerk, "Lehrer" => Berufe.Lehrer, "Bergführer" => Berufe.Bergfuehrer, "Ingenieur" => Berufe.Ingenieur, "Arzt" => Berufe.Arzt, "Anwalt" => Berufe.Anwalt,
        "Kameramann" => Berufe.Kamera, "Reich" => Berufe.Reich,
        _ => throw new InvalidDataException("Berufsgruppe " + gruppe),
    };

    /// <summary>Ski, Wald oder Bau, je nachdem was es dort gibt.</summary>
    private string Saisonstelle(string ort, int jahr) => Wuerfel.Choice(new[] { Berufe.Ski, Berufe.Wald, Berufe.Bau }.Where(b => R.GibtArbeit(ort, b, jahr)).ToArray());

    public void BeginneMit(int wer, string beruf, int geld)
    {
        _ = K.Regeln.Beruf(beruf);
        if (geld < 0) throw new ArgumentOutOfRangeException(nameof(geld));
        var g = _geld[wer];
        int alter = K.Bestand.Alter(wer);
        g.Wartet = "";
        (g.Lernt, g.Nebenjob, g.WillFuehren, g.Abitur) = ("", 0, false, !Geldregeln.BrauchtLehre(beruf));
        if (beruf == Berufe.Student) Studiert(wer, g, alter);
        else if (Geldregeln.BrauchtLehre(beruf)) g.Gelernt.Add(beruf);       // mit 15 gelernt, dafür kein Abitur (P300)
        else if (R.Studienjahre(beruf) is > 0 and var j)
        {
            if (alter >= R.FertigMit(beruf)) g.Gelernt.Add(beruf);
            else { Beginne(wer, g, beruf, Math.Min(j, R.FertigMit(beruf) - alter)); beruf = Berufe.Student; }
        }
        (g.Beruf, g.BerufSeit) = (beruf, K.Heute);
        (g.LohnVor, g.LohnAb, g.LohnBis) = (0, null, null); g.FehlTage.Clear();
        (g.Stand, g.Seit, g.SchuldenSeit) = (geld, K.Heute, null);
        if (IstSpieler(wer)) { _buchungen.Clear(); _spieltSeit = K.Heute; }
        Rechne(wer, g);
    }

    // ---- Fragen ---------------------------------------------------------------------------------------------------------------------

    /// <summary>Im Staatskader und in Ländern mit festem Gehalt hat niemand einen eigenen Beruf (P159, P160).</summary>
    public string Beruf(int wer) => R.Staatsland(Land(wer), K.Heute.Year) ? Berufe.Staat : _geld[wer].Beruf;

    /// <summary>In der Sowjetunion bis 1989 und in China plant der Staat, in Polen und der Tschechoslowakei zahlt er nur (P83).</summary>
    public bool ImKader(int wer) => R.Kader(Land(wer), K.Heute.Year);

    private bool DarfFuehren(int wer)
    {
        if (K.Bestand.Alter(wer) < R.D.GetProperty("bergfuehrer").GetProperty("ab_alter").GetInt32()) return false;
        foreach (var (f, mindestens) in R.FuehrerKann) if (K.Leute.Koennen(wer, f) < mindestens) return false;
        return true;
    }

    public Berufshindernis DarfBeruf(int wer, string beruf)
    {
        var g = _geld[wer];
        _ = K.Regeln.Beruf(beruf);
        if (R.Staatsland(Land(wer), K.Heute.Year) || beruf == Berufe.Staat) return Berufshindernis.Staatskader;
        if (g.Gelernt.Contains(beruf)) return beruf is Berufe.Lehrer or Berufe.Arzt or Berufe.Anwalt && g.AnerkanntAb > K.Heute ? Berufshindernis.NochNichtAnerkannt : Berufshindernis.Keins;
        if (R.Studienjahre(beruf) > 0) return g.Abitur ? Berufshindernis.Keins : Berufshindernis.KeinAbitur;
        return beruf switch
        {
            Berufe.Bergfuehrer => K.Bestand.Alter(wer) < 21 ? Berufshindernis.ZuJung : DarfFuehren(wer) ? Berufshindernis.Keins : Berufshindernis.KannZuWenig,
            Berufe.Ski or Berufe.Wald => R.GibtArbeit(Wer(wer).Heimat, beruf, K.Heute.Year) ? Berufshindernis.Keins : Berufshindernis.GibtEsHierNicht,
            Berufe.Profi => ReichtZumLeben(wer, g) ? Berufshindernis.Keins : Berufshindernis.KannNichtDavonLeben,
            Berufe.Reich => Berufshindernis.KannNichtDavonLeben,
            _ => Berufshindernis.Keins,
        };
    }

    public int Lohn(int wer) => (int)Math.Round(Grundlohn(wer, _geld[wer]));

    /// <summary>Der Lohn im Monat aufs Jahr verteilt, bei Studenten der vom Nebenjob.</summary>
    private double Grundlohn(int wer, Geldstand g)
    {
        string land = Land(wer), b = Beruf(wer);
        return b == Berufe.Student ? Nebenlohn(g, land) : R.Durchschnittslohn(b, land, K.Heute.Year, K.Ruhm.Lebenswerk(wer));
    }
    private double Nebenlohn(Geldstand g, string land) => g.Nebenjob == 0 ? 0 : R.Monatslohn(g.Nebenjob == 5 ? Berufe.Teilzeit5 : Berufe.Teilzeit11, land, K.Heute.Year);

    /// <summary>Was der Spieler für einen ganzen Monat wirklich bekommt, ohne Tage, an denen er unbezahlt fehlte. Führen wird am selben Tag bezahlt.</summary>
    private double LohnFuer(int wer, Geldstand g, int jahr, int monat, DateOnly? bis = null, string? als = null, string? dort = null)
    {
        string land = dort ?? Land(wer), b = als ?? Beruf(wer);
        if (b is Berufe.Bergfuehrer or Berufe.Profi or Berufe.Arbeitslos || K.Beziehungen.BleibtZuhause(wer)) return 0;
        DateOnly erster = new(jahr, monat, 1), letzter = erster.AddMonths(1).AddDays(-1);
        double voll = b == Berufe.Student ? Nebenlohn(g, land) : R.InSaison(b, monat, ImSueden(wer)) ? R.Monatslohn(b, land, jahr) : 0;
        int tageImMonat = letzter.Day; if (bis is { } b2 && b2 < letzter) letzter = b2;
        var ab = g.BerufSeit > erster ? g.BerufSeit : erster;
        if (g.LohnAb is { } l && l > ab) ab = l;
        if (g.GesperrtBis is { } s && s > ab) ab = s;
        if (ab > letzter) return 0;
        voll *= (letzter.DayNumber - ab.DayNumber + 1) / (double)tageImMonat;
        foreach (var x in g.Frei) if (x.Bis >= ab && x.Von <= letzter) voll -= VerlustIn(wer, g, x, ab, letzter);
        foreach (var (t, satz) in g.FehlTage) if (t >= ab.DayNumber && t <= letzter.DayNumber) voll -= satz;
        return Math.Max(0, voll);
    }

    /// <summary>
    /// Wer mitten im Monat die Stelle wechselt, bekommt die Tage davor noch nach der alten, mit dem nächsten Lohn (WM-FUNDE V F2).
    /// Vor jedem Wechsel aufzurufen, solange noch alles beim Alten ist.
    /// </summary>
    private void MerkeLohn(int wer, Geldstand g, string? als = null, string? land = null)
    {
        if (!IstSpieler(wer)) return;
        var gestern = K.Heute.AddDays(-1);
        bool bezahlt = g.LohnBis is { } b ? b >= gestern : K.Heute.Day == 1;
        if (!bezahlt) g.LohnVor += LohnFuer(wer, g, gestern.Year, gestern.Month, gestern, als, land);
        g.LohnAb = K.Heute;
    }

    // ---- Wechseln -------------------------------------------------------------------------------------------------------------------

    public bool WechsleBeruf(int wer, string beruf)
    {
        var g = _geld[wer];
        if (DarfBeruf(wer, beruf) != Berufshindernis.Keins) return false;
        if (beruf == g.Beruf) return true;
        // Teilzeit gilt für zwölf Monate (P79)
        if (Berufe.Teilzeittage(g.Beruf) > 0 && Berufe.Teilzeittage(beruf) > 0 && g.BerufSeit.AddMonths(12) > K.Heute) return false;
        g.Wartet = "";      // wer sich selbst entscheidet, wartet nicht mehr auf die alte Stelle (RED3-C, B3)
        if (g.Gelernt.Contains(beruf)) { SetzeBeruf(wer, g, beruf); return true; }
        if (Geldregeln.BrauchtLehre(beruf)) { Beginne(wer, g, beruf, R.Lehrjahre); SetzeBeruf(wer, g, Berufe.Lehre, true); return true; }
        if (R.Studienjahre(beruf) is > 0 and var j) { Beginne(wer, g, beruf, j); g.Nebenjob = 11; SetzeBeruf(wer, g, Berufe.Student, true); return true; }
        SetzeBeruf(wer, g, beruf);
        return true;
    }

    private void Beginne(int wer, Geldstand g, string beruf, int jahre) { (g.Lernt, g.LerntBis) = (beruf, K.Heute.AddYears(jahre)); Merke(g.LerntBis, "geld/fertig", wer); }

    /// <summary>Wie viele Tage im Monat ein Student nebenbei arbeitet, 0, 5 oder 11.</summary>
    public void SetzeNebenjob(int wer, int tage)
    {
        if (tage is not (0 or 5 or 11)) throw new ArgumentException("Neben dem Studium gehen 5 oder 11 Tage im Monat");
        var g = _geld[wer];
        if (g.Beruf == Berufe.Student && g.Nebenjob != tage) MerkeLohn(wer, g);
        g.Nebenjob = g.Beruf == Berufe.Student ? tage : 0;
        Rechne(wer, g);
    }

    public void Kuendige(int wer) { var g = _geld[wer]; g.Wartet = ""; SetzeBeruf(wer, g, Berufe.Arbeitslos); }

    private void SetzeBeruf(int wer, Geldstand g, string neu, bool lernt = false)
    {
        string alt = g.Beruf;
        if (alt != neu) MerkeLohn(wer, g);
        if (!lernt && g.Lernt.Length > 0) { g.Lernt = ""; g.Nebenjob = 0; g.PauseBis = null; }
        if (alt == neu) { Rechne(wer, g); return; }
        // Was er schon freihatte, muss er bei der neuen Stelle neu anmelden
        var frei = NimmFreiesWeg(wer, g);
        (g.Beruf, g.BerufSeit) = (neu, K.Heute);
        if (neu == Berufe.Bergfuehrer) g.WillFuehren = false;
        g.Fehlt.Clear();
        MeldeWiederAn(wer, g, frei);
        NachBerufswechsel(wer, g);
        Rechne(wer, g);
        Melde(new BerufGewechselt(wer, alt, neu));
    }
    /// <summary>Alles, was er noch frei hätte, kommt aus der Liste und wird zurückgerechnet.</summary>
    private List<Freizeit> NimmFreiesWeg(int wer, Geldstand g) { var frei = g.Frei.Where(x => x.Bis >= K.Heute).ToList(); foreach (var x in frei) g.Frei.Remove(x); foreach (var x in frei) NurZurueck(wer, g, x); return frei; }
    private void MeldeWiederAn(int wer, Geldstand g, List<Freizeit> frei) { foreach (var x in frei) { var neu = MeldeAn(wer, g, x.Von, x.Plan, x.Fahrt, x.Bezahlt); (neu.Entschuldigt, neu.KrankAb, neu.KrankBis) = (x.Entschuldigt, x.KrankAb, x.KrankBis); } }
    partial void NachBerufswechsel(int wer, Geldstand g);

    /// <summary>Er ist seine Stelle los und findet nach einem Monat wieder so eine (P79).</summary>
    private void VerliertStelle(int wer, Geldstand g)
    {
        string alt = g.Beruf;
        SetzeBeruf(wer, g, Berufe.Arbeitslos);
        g.Wartet = alt;
        Merke(K.Heute.AddMonths(R.D.GetProperty("fehltage").GetProperty("neue_stelle_nach_monaten").GetInt32()), "geld/stelle", wer, 0, alt);
    }

    public bool FamilieLebtVomKlettern(int wer) { var g = _geld[wer]; return Beruf(wer) == Berufe.Profi && HatFamilie(wer) && Partnerlohn(wer) < Kosten(wer, g, Lebensart.Sparsam); }
    public void SuchtStelle(int wer)
    {
        var g = _geld[wer]; if (IstSpieler(wer) || g.Wartet.Length > 0) return; g.Wartet = SucheArbeit(wer, g);
        Merke(K.Heute.AddMonths(R.D.GetProperty("fehltage").GetProperty("neue_stelle_nach_monaten").GetInt32()), "geld/stelle", wer, 0, g.Wartet);
    }

    /// <summary>Der Staat zahlt nicht mehr, ab jetzt zählt der eigene Beruf (P160).</summary>
    private void StaatIstVorbei(int wer, Geldstand g)
    {
        MerkeLohn(wer, g, Berufe.Staat);
        g.BerufSeit = K.Heute;
        if (IstSpieler(wer) || g.Beruf is not (Berufe.Arbeitslos or Berufe.Profi)) return;
        g.Beruf = SucheArbeit(wer, g);
    }

    /// <summary>Was ein Umzug mit der Stelle macht (P205). Kosten und Wohnung stehen beim Haushalt.</summary>
    private void Zieht(int wer, Geldstand g, string von, string nach, bool nichtsDabei = false)
    {
        var k = Wer(wer);
        string alt = R.Land(k.Land, von, K.Heute.Year), neu = R.Land(k.Land, nach, K.Heute.Year);
        double km = R.Lage(von) is { } a && R.Lage(nach) is { } b ? Geldregeln.Km(a, b) : 0;
        var u = K.Regeln.Daten["umziehen"];
        // Wer einfach nicht heimfährt, hat keinen Möbelwagen. Was er zuhause hatte, ist weg (P187)
        if (nichtsDabei) { g.Kredite.RemoveAll(c => c.Wohnung); if (g.Eigen > 0 || g.Wohnung > Wohnung.Klein) SetzeWohnung(wer, g, Wohnung.Klein, 0, false); }
        else ZiehtKosten(wer, g, alt, neu, km, K.Zeit.Fahrpreis(von, nach, K.Heute));
        MerkeStufe(wer, g);
        if (!Berufe.OhneDienst(g.Beruf) && km > u.GetProperty("stelle_bleibt_bis_km").GetDouble())
        {
            // Beim Urlaub zählt das wie eine neue Stelle. Die Tage, die er dieses Jahr schon hatte, bleiben weg (REDWM 30)
            MerkeLohn(wer, g, R.Staatsland(alt, K.Heute.Year) ? Berufe.Staat : g.Beruf, alt);
            var frei = NimmFreiesWeg(wer, g); g.BerufSeit = K.Heute; MeldeWiederAn(wer, g, frei);
            bool ausland = alt != neu && !(alt is "DDR" or "Deutschland" && neu is "DDR" or "Deutschland");
            if (ausland)
            {
                g.GesperrtBis = K.Heute.AddMonths(u.GetProperty("monate_ohne_lohn").GetProperty("ausland").GetInt32());
                Merke(g.GesperrtBis.Value, "geld/gesperrt", wer);
                g.AnerkanntAb = K.Heute.AddMonths(12);
                if (g.Beruf is Berufe.Lehrer or Berufe.Arzt or Berufe.Anwalt)
                {
                    string gelernt = g.Beruf;
                    SetzeBeruf(wer, g, Berufe.Hilfsarbeit);
                    g.Wartet = gelernt;
                    Merke(g.AnerkanntAb.Value, "geld/stelle", wer, 0, gelernt);
                }
            }
            if (!R.GibtArbeit(nach, g.Beruf, K.Heute.Year)) SetzeBeruf(wer, g, Berufe.Bau);     // ANNAHME: Wo es keine Ski- oder Waldarbeit gibt, geht er auf den Bau
        }
        Rechne(wer, g);
    }
    partial void ZiehtKosten(int wer, Geldstand g, string altesLand, string neuesLand, double km, int fahrpreis);
}
