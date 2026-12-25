namespace MountainMaster.Kern.Karriere.Geld;

// Arbeitstage, Urlaub, unbezahlt fehlen und zu spät kommen (P79, P218)
public sealed partial class Geldthema
{
    private void VerbindeUrlaub()
    {
        // ANNAHME: Wer auf eine geplante Fahrt gesetzt wird, hat dafür freigenommen. Bezahlt wird es erst, wenn er wirklich fährt
        Auf<FahrtGeplant>(m => { foreach (int w in m.Fahrt.Leute.ToArray()) if (_geld.Finde(w) is { } g) FreiFuer(w, g, m.Fahrt); });
        Auf<FahrtGeplatzt>(m => { foreach (int w in m.Fahrt.Leute) NichtMehrFrei(w, m.Fahrt.Nr); });
        Auf<NichtDabei>(m => NichtMehrFrei(m.Wer, m.Fahrt.Nr));
        Auf<FahrtBeginnt>(m =>
        {
            foreach (int w in m.Fahrt.Leute)
            {
                if (_geld.Finde(w) is not { } g) continue;
                FreiFuer(w, g, m.Fahrt);        // wer später dazukam oder verschoben hat, meldet sich hier neu an
                foreach (var x in g.Frei) if (x.Fahrt == m.Fahrt.Nr) BucheVerlust(w, g, x);
                if (!IstSpieler(w)) Rechne(w, g);
            }
        });
        Auf<FahrtVorbei>(m => { foreach (int w in m.Fahrt.Leute) if (_geld.Finde(w) is { } g) KommtZurueck(w, g, m.Fahrt); });
        Auf<Verletzt>(m => { if (_geld.Finde(m.Wer) is { } g) LiegtKrank(m.Wer, g, m.Bis); });
    }

    // ---- Wann gearbeitet wird -------------------------------------------------------------------------------------------------------

    /// <summary>Wäre das in seinem Beruf ein Arbeitstag, ohne Urlaub und Krankheit?</summary>
    private bool Dienst(string beruf, Geldstand g, bool sueden, bool spieler, DateOnly tag)
    {
        bool woche = tag.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
        switch (beruf)
        {
            case Berufe.Arbeitslos or Berufe.Profi or Berufe.Staat or Berufe.Reich: return false;
            case Berufe.Lehrer: return woche && !R.SindFerien(tag, sueden);
            case Berufe.Student: return woche && (Studientag(g, sueden, tag) || Nebentag(g, tag));
            case Berufe.Teilzeit5 or Berufe.Teilzeit11 or Berufe.Teilzeit16: return woche && Werktag(tag) <= Berufe.Teilzeittage(beruf);     // ANNAHME: am Stück ab Monatsanfang, der Rest des Monats ist frei
            case Berufe.Ski or Berufe.Wald: return tag.DayOfWeek != DayOfWeek.Sunday && R.InSaison(beruf, tag.Month, sueden);
            case Berufe.Bau: return woche && R.InSaison(beruf, tag.Month, sueden);
            // Der Spieler trägt seine Führungstage selbst in den Wochenplan ein (P90). Bei anderen zählen die ersten Tage im Monat
            case Berufe.Bergfuehrer: return !spieler && tag.DayOfWeek != DayOfWeek.Sunday && OhneSonntag(tag) <= R.Fuehrertage(tag.Month, sueden);
            default: return woche;
        }
    }

    private bool Studientag(Geldstand g, bool sueden, DateOnly tag) => !(g.PauseBis > tag) && Werktag(tag) <= R.D.GetProperty("studientage_im_monat").GetInt32() && !R.SindFerien(tag, sueden);
    private bool Nebentag(Geldstand g, DateOnly tag) { int n = Werktag(tag) - R.D.GetProperty("studientage_im_monat").GetInt32(); return n > 0 && n <= g.Nebenjob; }

    /// <summary>Der wievielte Tag von Montag bis Freitag in diesem Monat.</summary>
    private static int Werktag(DateOnly tag)
    {
        int n = 0;
        for (int d = tag.Day, w = (int)tag.DayOfWeek; d >= 1; d--, w = (w + 6) % 7) if (w is not (0 or 6)) n++;
        return n;
    }
    private static int OhneSonntag(DateOnly tag) => tag.Day - (tag.Day - (int)tag.DayOfWeek + 6) / 7;

    public bool Arbeitet(int wer, DateOnly tag)
    {
        var g = _geld[wer];
        if (g.GesperrtBis > tag || K.Leute.KrankBis(wer) > tag) return false;
        foreach (var x in g.Frei) if (x.Von <= tag && tag <= x.Bis) return false;
        return Dienst(Beruf(wer), g, ImSueden(wer), IstSpieler(wer), tag);
    }

    // ---- Urlaub ---------------------------------------------------------------------------------------------------------------------

    public int Urlaubsrest(int wer, int jahr)
    {
        var g = _geld[wer];
        double anteil = R.Urlaubsanteil(Beruf(wer));
        if (anteil == 0 || g.BerufSeit.Year > jahr) return 0;
        double tage = R.Urlaubstage(R.Land(Wer(wer), jahr), jahr) * anteil;
        // Im ersten Jahr einer neuen Stelle für jeden Monat, der noch kommt, ein Zwölftel
        if (g.BerufSeit.Year == jahr) tage = tage * (12 - g.BerufSeit.Month + (g.BerufSeit.Day == 1 ? 1 : 0)) / 12;
        return Math.Max(0, (int)Math.Round(tage, MidpointRounding.AwayFromZero) - g.UrlaubWeg.GetValueOrDefault(jahr));
    }

    /// <summary>Was es ihn kostet, in dieser Zeit wegzubleiben. Ändert nichts.</summary>
    private Freizeit Berechne(int wer, Geldstand g, DateOnly von, DateOnly bis)
    {
        var x = new Freizeit { Von = von, Plan = bis, Bis = bis };
        string b = Beruf(wer);
        if (Berufe.OhneDienst(b) || bis < von) return x;
        bool sueden = ImSueden(wer), spieler = IstSpieler(wer);
        if (b is Berufe.Lehrer or Berufe.Student)
        {
            for (var t = von; t <= bis; t = t.AddDays(1))
            {
                if (t.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || (b == Berufe.Lehrer ? R.SindFerien(t, sueden) : !Studientag(g, sueden, t))) continue;
                // Erst nach den nächsten Sommerferien geht es weiter (P218)
                var wieder = R.NachDenFerien(bis, sueden);
                if (b == Berufe.Lehrer) (x.Erster, x.Bis) = (t, wieder.AddDays(-1));
                else x.Verschoben = wieder.DayNumber - t.DayNumber;
                break;
            }
        }
        if (R.Urlaubsanteil(b) > 0)
            for (int jahr = von.Year; jahr <= bis.Year; jahr++)
            {
                int rest = Urlaubsrest(wer, jahr), tage = 0;
                if (rest == 0) continue;
                var ende = jahr == bis.Year ? bis : new DateOnly(jahr, 12, 31);
                for (var t = jahr == von.Year ? von : new DateOnly(jahr, 1, 1); t <= ende && tage < rest; t = t.AddDays(1)) if (Dienst(b, g, sueden, spieler, t)) tage++;
                if (tage > 0) x.Urlaub.Add((jahr, tage));
            }
        double verlust = VerlustIn(wer, g, x, von, x.Bis);
        x.Verlust = (int)Math.Round(verlust);
        if (b == Berufe.Lehre && verlust > 0) x.Verschoben = 365;      // wer in der Lehre länger fehlt, verliert das Jahr (P300)
        return x;
    }

    /// <summary>Der Lohn, der ihm in dieser Freizeit zwischen zwei Tagen entgeht. Der bezahlte Urlaub kommt in jedem Jahr zuerst dran.</summary>
    private double VerlustIn(int wer, Geldstand g, Freizeit x, DateOnly von, DateOnly bis)
    {
        string b = Beruf(wer), land = Land(wer);
        if (Berufe.OhneDienst(b)) return 0;
        if (b == Berufe.Lehrer)
        {
            if (x.Erster is not { } e) return 0;
            var (v, n) = (e > von ? e : von, x.Bis < bis ? x.Bis : bis);
            return Math.Max(0, n.DayNumber - v.DayNumber + 1) / Geldregeln.TageImMonat * R.Monatslohn(b, land, K.Heute.Year);
        }
        bool sueden = ImSueden(wer), spieler = IstSpieler(wer);
        double satz = b == Berufe.Student ? (g.Nebenjob == 0 ? 0 : Nebenlohn(g, land) / g.Nebenjob) : R.Tageslohn(b, land, K.Heute.Year, K.Ruhm.Lebenswerk(wer));
        double summe = 0;
        int bezahlt = 0, jahr = 0;
        for (var t = x.Von; t <= bis && t <= x.Bis; t = t.AddDays(1))
        {
            if (t.Year != jahr) { jahr = t.Year; bezahlt = 0; foreach (var (j, n) in x.Urlaub) if (j == jahr) bezahlt = n; }
            if (b == Berufe.Student ? !Nebentag(g, t) || t.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday : !Dienst(b, g, sueden, spieler, t)) continue;
            if (bezahlt > 0) { bezahlt--; continue; }
            if (t >= von) summe += satz;
        }
        return summe;
    }

    /// <summary>Freinehmen geht immer, niemand muss dafür kündigen (P218). Die Frage ist nur, was es kostet.</summary>
    public Urlaubsauskunft Urlaub(int wer, DateOnly von, DateOnly bis) => new(true, Berechne(wer, _geld[wer], von, bis).Verlust, false);

    public bool NimmFrei(int wer, DateOnly von, DateOnly bis)
    {
        if (bis < von) return false;
        var g = _geld[wer];
        MeldeAn(wer, g, von, bis, 0, true);
        return true;
    }

    private Freizeit MeldeAn(int wer, Geldstand g, DateOnly von, DateOnly bis, int fahrt, bool bezahlt)
    {
        g.Frei.RemoveAll(y => y.Bis < K.Heute.AddDays(-40));      // der letzte Monat zählt noch für den Lohn des Spielers
        foreach (int j in g.UrlaubWeg.Keys.Where(j => j < K.Heute.Year).ToList()) g.UrlaubWeg.Remove(j);
        var x = Berechne(wer, g, von, bis);
        x.Fahrt = fahrt;
        g.Frei.Add(x);
        foreach (var (j, t) in x.Urlaub) g.UrlaubWeg[j] = g.UrlaubWeg.GetValueOrDefault(j) + t;
        if (x.Verschoben > 0 && g.Lernt.Length > 0)
        {
            g.LerntBis = g.LerntBis.AddDays(x.Verschoben);
            if (g.Beruf == Berufe.Student) g.PauseBis = R.NachDenFerien(bis, ImSueden(wer));
        }
        if (bezahlt) BucheVerlust(wer, g, x);
        return x;
    }

    /// <summary>Bei anderen geht der verlorene Lohn auf einmal ab, beim Spieler Monat für Monat vom Lohn.</summary>
    private void BucheVerlust(int wer, Geldstand g, Freizeit x)
    {
        if (x.Bezahlt) return;
        x.Bezahlt = true;
        if (!IstSpieler(wer)) Buche(wer, -x.Verlust, nameof(Einnahme.Lohn));
    }

    private void GibZurueck(int wer, Geldstand g, Freizeit x)
    {
        g.Frei.Remove(x);
        foreach (var (j, t) in x.Urlaub) if (g.UrlaubWeg.ContainsKey(j) && (g.UrlaubWeg[j] -= t) <= 0) g.UrlaubWeg.Remove(j);
        if (x.Verschoben > 0 && g.Lernt.Length > 0) { g.LerntBis = g.LerntBis.AddDays(-x.Verschoben); if (g.LerntBis <= K.Heute) g.LerntBis = K.Heute.AddDays(1); g.PauseBis = null; Merke(g.LerntBis, "geld/fertig", wer); }
        if (x.Bezahlt && !IstSpieler(wer)) Buche(wer, x.Verlust, nameof(Einnahme.Lohn));
    }

    // ---- Fahrten --------------------------------------------------------------------------------------------------------------------

    private void FreiFuer(int wer, Geldstand g, Fahrt f)
    {
        var bis = f.Rueckkehr.AddDays(-1);
        if (bis < f.Abreise) bis = f.Abreise;
        var da = g.Frei.FirstOrDefault(x => x.Fahrt == f.Nr);
        if (da is not null && da.Von == f.Abreise && da.Plan == bis) return;
        if (da is not null) GibZurueck(wer, g, da);
        // Hat er sich für diese Zeit schon selbst freigenommen, gehört das jetzt zur Fahrt
        else if (g.Frei.FirstOrDefault(x => x.Fahrt == 0 && x.Von <= f.Abreise && x.Plan >= bis) is { } eigen) { eigen.Fahrt = f.Nr; return; }
        MeldeAn(wer, g, f.Abreise, bis, f.Nr, false);
    }

    private void NichtMehrFrei(int wer, int fahrt)
    {
        if (_geld.Finde(wer) is not { } g || g.Frei.FirstOrDefault(x => x.Fahrt == fahrt) is not { } x) return;
        GibZurueck(wer, g, x);
        if (!IstSpieler(wer)) Rechne(wer, g);
    }

    public void Entschuldige(int wer, int fahrtNr) { if (_geld.Finde(wer)?.Frei.FirstOrDefault(x => x.Fahrt == fahrtNr) is { } x) x.Entschuldigt = true; }

    private void KommtZurueck(int wer, Geldstand g, Fahrt f)
    {
        if (g.Frei.FirstOrDefault(y => y.Fahrt == f.Nr) is not { } x) return;
        bool entschuldigt = x.Entschuldigt || K.Leute.KrankBis(wer) > K.Heute;
        var letzter = K.Heute.AddDays(-1);
        if (letzter < x.Plan && letzter >= x.Von)
        {
            // Früher zurück als gedacht, der Rest vom Urlaub bleibt ihm
            bool bezahlt = x.Bezahlt;
            GibZurueck(wer, g, x);
            MeldeAn(wer, g, x.Von, letzter, f.Nr, bezahlt).Fahrt = 0;
        }
        else
        {
            x.Fahrt = 0;
            if (letzter > x.Bis) Verspaetet(wer, g, x, letzter, entschuldigt);
        }
        if (!IstSpieler(wer) && _geld.Finde(wer) == g) Rechne(wer, g);
    }

    private void Verspaetet(int wer, Geldstand g, Freizeit x, DateOnly letzter, bool entschuldigt)
    {
        string b = Beruf(wer);
        bool sueden = ImSueden(wer);
        int tage = 0;
        // Was schon wegen einer Verletzung ohne Lohn war, zählt hier nicht noch einmal
        for (var t = x.Bis.AddDays(1); t <= letzter; t = t.AddDays(1)) if (!(g.KrankBezahltBis > t) && Dienst(b, g, sueden, IstSpieler(wer), t)) tage++;
        if (tage == 0) return;
        double satz = b == Berufe.Student ? (g.Nebenjob == 0 ? 0 : Nebenlohn(g, Land(wer)) / 11) : R.Tageslohn(b, Land(wer), K.Heute.Year, K.Ruhm.Lebenswerk(wer));
        Buche(wer, -(int)Math.Round(tage * satz), nameof(Einnahme.Lohn));
        var r = R.D.GetProperty("fehltage");
        // Wer selbständig ist, hat keinen Chef. Bergführer sind es auch
        if (entschuldigt || b is Berufe.Arzt or Berufe.Anwalt or Berufe.Bergfuehrer or Berufe.Student) { Melde(new Fehltage(wer, tage, Fehlfolge.NurDerLohn)); return; }
        g.Fehlt.RemoveAll(y => y.Tag <= K.Heute.AddMonths(-r.GetProperty("in_monaten").GetInt32()));
        g.Fehlt.Add((K.Heute, tage));
        int alle = g.Fehlt.Sum(y => y.Tage);
        var folge = alle >= r.GetProperty("kuendigung_ab").GetInt32() ? Fehlfolge.Kuendigung : alle >= r.GetProperty("verwarnung_ab").GetInt32() ? Fehlfolge.Verwarnung : Fehlfolge.Spruch;
        Melde(new Fehltage(wer, tage, folge));
        if (folge == Fehlfolge.Kuendigung) VerliertStelle(wer, g);
    }

    /// <summary>Wer verletzt zuhause liegt, ist entschuldigt, bekommt für diese Tage aber keinen Lohn (P79).</summary>
    private void LiegtKrank(int wer, Geldstand g, DateOnly bis)
    {
        var von = g.KrankBezahltBis > K.Heute ? g.KrankBezahltBis.Value : K.Heute;
        if (bis <= von) return;
        g.KrankBezahltBis = bis;
        string b = Beruf(wer);
        if (Berufe.OhneDienst(b)) return;
        bool sueden = ImSueden(wer);
        int tage = 0;
        for (var t = von; t < bis; t = t.AddDays(1)) if (Dienst(b, g, sueden, IstSpieler(wer), t) && (b != Berufe.Student || Nebentag(g, t)) && !g.Frei.Any(x => x.Von <= t && t <= x.Bis)) tage++;
        double satz = b == Berufe.Student ? (g.Nebenjob == 0 ? 0 : Nebenlohn(g, Land(wer)) / g.Nebenjob) : R.Tageslohn(b, Land(wer), K.Heute.Year, K.Ruhm.Lebenswerk(wer));
        Buche(wer, -(int)Math.Round(tage * satz), nameof(Einnahme.Lohn));
    }
}
