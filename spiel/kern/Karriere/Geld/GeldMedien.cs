namespace MountainMaster.Kern.Karriere.Geld;

// Die Geschichte vor der Tour verkaufen: Buch, Exklusivrechte und Film (P142 bis P144)
public sealed partial class Geldthema
{
    private readonly SortedDictionary<int, Medienvertrag> _medien = new();

    private void VerbindeMedien()
    {
        Faellig("geld/buchfrist", v => { if (_medien.TryGetValue((int)v.Zahl, out var m)) { if (m.Frist > K.Heute) Merke(m.Frist, "geld/buchfrist", m.Wer, m.Nr); else NichtGeliefert(m); } });
        K.Fragen.BeiAntwort("geld/verlag", (f, wahl) => { if (wahl == 0) VerkaufeVorab(K.Spieler, (int)f.Zahl, Enum.Parse<Medium>(f.Angabe)); });
        Faellig("geld/buch", v => { if (_medien.TryGetValue((int)v.Zahl, out var m)) MedienFertig(m.Nr, (int)Math.Round(Math.Max(0, m.Wert) * R.Medienanteil(m.Was) * R.Ankommen(Wuerfel.Random()))); });
        Faellig("geld/tantieme", v => Bekomme(v.Wer, (int)v.Zahl, Enum.Parse<Einnahme>(v.Angabe)));
        // Stirbt er, endet der Vertrag, und von der Familie holt niemand etwas
        Auf<Gestorben>(m => { foreach (var x in _medien.Values.Where(x => x.Wer == m.Wer).ToArray()) _medien.Remove(x.Nr); });
    }

    private double Rekord(string ziel, bool erste, bool neueRoute)
    {
        var r = K.Regeln.Daten["tourwert"].GetProperty("rekorde");
        return erste ? r.GetProperty("berg")[0].GetDouble() : neueRoute ? r.GetProperty("route")[0].GetDouble() : 0;
    }

    private Medienangebot? Angebot(int wer, string ziel, string route, bool kameramann, int jahr, Medium was)
    {
        var g = _geld[wer];
        var d = R.D.GetProperty("geschichte");
        double ruhm = K.Ruhm.Ruhm(wer), anteil = R.Medienanteil(was);
        if (was == Medium.Film)
        {
            // Ohne Kameramann filmt man selbst, das geht erst ab 1970 (P144)
            if (ruhm < d.GetProperty("film_ab_ruhm").GetInt32() || !kameramann && jahr < d.GetProperty("selbst_filmen_ab").GetInt32()) return null;
            anteil *= R.Filmanteil(true, true, kameramann);
        }
        // Der Verlag rechnet mit einem Erfolg am Ziel. Nach einem Flop zählt nur noch der Name
        bool neu = route.Length > 0 && K.Fern.Routen(ziel).Any(r => r.Id == route && !r.Bekannt);
        double geschichte = g.Verlag == Verlagsruf.Flop ? 0 : R.Geschichte(R.Bergwert(ziel), Rekord(ziel, !K.Ruhm.SchonGeschafft(ziel), neu), false, true);
        int erwartet = (int)Math.Round(R.WertDerTour(ruhm, geschichte) * anteil), vor = (int)Math.Round(erwartet * d.GetProperty(g.Verlag == Verlagsruf.Riesenerfolg ? "vorschuss_nach_riesenerfolg" : "vorschuss").GetDouble());
        if (vor < Werte.GetProperty("medien_ab").GetInt32()) return null;
        return new Medienangebot(was, g.Verlag switch { Verlagsruf.Erfolg => Medienvertragsart.ErstDieTour, Verlagsruf.ZweiErfolge or Verlagsruf.Riesenerfolg => Medienvertragsart.Frei, _ => Medienvertragsart.NurFuerDieTour }, erwartet, vor);
    }

    public Medienangebot? Bietet(int wer, int fahrtNr, Medium was)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { Stand: Fahrtstand.Geplant } f || f.Leiter != wer || !_kassen.TryGetValue(fahrtNr, out var k) || k.Bezahlt || ImKader(wer)) return null;
        if (_medien.Values.Any(m => m.Fahrt == fahrtNr && m.Was == was)) return null;
        double traut = f.Art == Fahrtart.Expedition ? K.Expeditionen.Zutrauen(wer) : 1; return traut <= 0 ? null : Angebot(wer, f.Ziel, f.Route, f.Leute.Any(w => Beruf(w) == "CAMERA"), f.Abreise.Year, was) is not { } a ? null : traut >= 1 ? a : a with { Vorschuss = (int)(a.Vorschuss * traut) };
    }

    /// <summary>Er nimmt das kleinste Angebot, das reicht, sonst das größte (P251).</summary>
    private void VerkaufeGeschichte(Fahrt f, Fahrtkasse k, int fehlt)
    {
        if (k.Verkauft || !Unterschreibt(f.Leiter, true)) return;
        var a = Enum.GetValues<Medium>().Select(m => Bietet(f.Leiter, f.Nr, m)).OfType<Medienangebot>().OrderBy(x => x.Vorschuss).ToArray();
        if (a.Length > 0) VerkaufeVorab(f.Leiter, f.Nr, (a.FirstOrDefault(x => x.Vorschuss >= fehlt) ?? a[^1]).Was);
    }

    public int VerkaufeVorab(int wer, int fahrtNr, Medium was)
    {
        if (Bietet(wer, fahrtNr, was) is not { } a) return 0;
        var k = _kassen[fahrtNr];
        var f = K.Fahrten.Finde(fahrtNr)!;
        var m = new Medienvertrag { Nr = _naechsterVertrag++, Wer = wer, Fahrt = fahrtNr, Was = was, Art = a.Art, Vorschuss = a.Vorschuss, Erwartet = a.Erwartet, Frist = f.Rueckkehr.AddYears(R.D.GetProperty("geschichte").GetProperty("frist_jahre").GetInt32()), MitGeschichte = _geld[wer].Verlag != Verlagsruf.Flop };
        _medien.Add(m.Nr, m);
        k.Verkauft = true;
        // Beim freien Vertrag gehört alles sofort ihm. Andere legen es trotzdem zuerst in die Tour, denn dafür haben sie verkauft
        if (a.Art == Medienvertragsart.Frei && IstSpieler(wer)) { m.Privat = a.Vorschuss; Buche(wer, a.Vorschuss, Woher(was).ToString()); }
        else k.Topf.Add(new Zuschuss { Geber = "m" + m.Nr, Betrag = a.Vorschuss, Rest = a.Vorschuss });
        Merke(m.Frist, "geld/buchfrist", wer, m.Nr); MerkeKnapp(m);
        Melde(new VertragGeschlossen(wer, was == Medium.Film ? Geberart.Sender : Geberart.Verlag, "", a.Vorschuss, fahrtNr));
        return m.Nr;
    }

    // ---- Die Geschichte nach der Tour verkaufen (P142) ------------------------------------------------------------------------------------

    public Medienangebot? BietetDanach(int wer, double geschichte, Medium was, double malWert = 1)
    {
        if (_geld.Finde(wer) is not { } g || !K.Bestand.Lebt(wer) || ImKader(wer)) return null;
        var d = R.D.GetProperty("geschichte");
        double ruhm = K.Ruhm.Ruhm(wer);
        if (was == Medium.Film && ruhm < d.GetProperty("film_ab_ruhm").GetInt32()) return null;
        // Die Tour ist vorbei, die Geschichte steht fest. Nach einem Flop zählt eine gute Geschichte wieder voll
        int erwartet = (int)Math.Round(R.WertDerTour(ruhm, geschichte) * R.Medienanteil(was) * malWert), vor = (int)Math.Round(erwartet * d.GetProperty(g.Verlag == Verlagsruf.Riesenerfolg ? "vorschuss_nach_riesenerfolg" : "vorschuss").GetDouble());
        return vor < Werte.GetProperty("medien_ab").GetInt32() ? null : new Medienangebot(was, Medienvertragsart.Frei, erwartet, vor);
    }

    public int VerkaufeDanach(int wer, int fahrtNr, double geschichte, Medium was, double malWert = 1)
    {
        if (_medien.Values.Any(m => m.Wer == wer && m.Fahrt == fahrtNr && m.Was == was) || BietetDanach(wer, geschichte, was, malWert) is not { } a) return 0;
        var m = new Medienvertrag { Nr = _naechsterVertrag++, Wer = wer, Fahrt = fahrtNr, Was = was, Art = a.Art, Vorschuss = a.Vorschuss, Erwartet = a.Erwartet, Privat = a.Vorschuss, Frist = K.Heute.AddYears(R.D.GetProperty("geschichte").GetProperty("frist_jahre").GetInt32()), MitGeschichte = geschichte > 0 };
        _medien.Add(m.Nr, m);
        Buche(wer, a.Vorschuss, Woher(was).ToString());
        Merke(m.Frist, "geld/buchfrist", wer, m.Nr); MerkeKnapp(m);
        Melde(new VertragGeschlossen(wer, was == Medium.Film ? Geberart.Sender : Geberart.Verlag, "", a.Vorschuss, fahrtNr));
        return m.Nr;
    }

    public IReadOnlyList<Medienvertragsangabe> Medienvertraege(int wer) => _medien.Count == 0 ? Array.Empty<Medienvertragsangabe>() : _medien.Values.Where(m => m.Wer == wer).Select(m => new Medienvertragsangabe(m.Nr, m.Fahrt, m.Was, m.Art, m.Vorschuss, m.Erwartet, m.Frist, m.Aufschub)).ToArray();

    /// <summary>Eine Stufe schlechter. ANNAHME: Ein Neuling bleibt ein Neuling, ein Flop ist es deshalb noch nicht.</summary>
    public void LesungenAusgelassen(int wer) { if (_geld.Finde(wer) is { } g) g.Verlag = g.Verlag switch { Verlagsruf.Riesenerfolg => Verlagsruf.ZweiErfolge, Verlagsruf.ZweiErfolge => Verlagsruf.Erfolg, Verlagsruf.Erfolg => Verlagsruf.Neuling, var v => v }; }

    /// <summary>Ab Ruhm 2.000 fragen Verlag, Zeitung und Sender selbst an (P249). Der Spieler bekommt das beste Angebot gezeigt, die anderen kann er trotzdem nehmen.</summary>
    private void VerlagFragtSpieler(Fahrt f, Fahrtkasse k)
    {
        if (k.Verkauft || K.Ruhm.Ruhm(f.Leiter) < R.D.GetProperty("geschichte").GetProperty("fragen_selbst_ab_ruhm").GetInt32() || Frist(f) <= K.Heute) return;
        if (Enum.GetValues<Medium>().Select(m => Bietet(f.Leiter, f.Nr, m)).OfType<Medienangebot>().MaxBy(x => x.Vorschuss) is not { } a) return;
        // Wer die Geschichte verkauft, gibt die Rechte der anderen her. Seine Figur macht das nur, wenn das Geld fehlt
        K.Fragen.Stelle("geld/verlag", Geldtexte.Von(a, K.Regeln.Berge[f.Ziel].Name), new[] { Geldtexte.Ja, Geldtexte.Nein }, Luecke(f, k) > 0 ? 0 : 1, 1, Frist(f), zahl: f.Nr, angabe: a.Was.ToString());
    }

    public bool BitteUmAufschub(int vertragNr)
    {
        if (!_medien.TryGetValue(vertragNr, out var m) || m.Aufschub) return false;
        (m.Aufschub, m.Frist) = (true, m.Frist.AddYears(1));
        return true;
    }

    private static Einnahme Woher(Medium m) => m switch { Medium.Buch => Einnahme.Buch, Medium.Film => Einnahme.Film, _ => Einnahme.Presse };

    private void MedienZurueck(int nr, Zuschuss z, bool geplatzt)
    {
        if (geplatzt || !_medien.TryGetValue(nr, out var m) || z.Rest <= 0) return;
        if (m.Art == Medienvertragsart.NurFuerDieTour) { m.Zurueck = z.Rest; return; }      // der Verlag hat es wieder, das verlangt er nicht noch einmal
        m.Privat = z.Rest;
        Buche(m.Wer, z.Rest, Woher(m.Was).ToString());
    }

    /// <summary>Die Tour fällt aus. Im Topf Gebliebenes ist schon zurück, privat Bekommenes zahlt er zurück.</summary>
    private void MedienGeplatzt(Medienvertrag m)
    {
        _medien.Remove(m.Nr);
        if (m.Privat > 0 && _geld.Finde(m.Wer) is not null) Muss(m.Wer, m.Privat, Zahlgrund.Sonstiges);
    }

    private void MedienNachDemBerg(Fahrt f, Bergergebnis e, bool erste)
    {
        foreach (var m in _medien.Values)
        {
            if (m.Fahrt != f.Nr) continue;
            bool drama = f.Leute.Any(w => !K.Bestand.Lebt(w));
            double g = R.Geschichte(R.Bergwert(f.Ziel), e.Oben.Count == 0 ? 0 : Rekord(f.Ziel, erste, e.NeueRoute), drama, e.Oben.Count > 0);
            m.MitGeschichte = g > 0;
            double anteil = m.Was != Medium.Film ? 1 : R.Filmanteil(e.Oben.Count > 0, e.Oben.Count == 0, f.Leute.Any(w => _geld.Finde(w) is not null && Beruf(w) == "CAMERA"));
            m.Wert = (int)Math.Round(R.WertDerTour(K.Ruhm.Ruhm(m.Wer), g) * anteil);
            // Thema 7 schreibt die Bücher. Ohne es, etwa in einer Prüfung, sind sie nach 18 Monaten da, wenn der Schalter an ist
            if (!IstSpieler(m.Wer) && Werte.GetProperty("buecher_von_selbst_bis_thema_ruhm").GetBoolean()) Merke(K.Heute.AddMonths(m.Was == Medium.Exklusivrechte ? 1 : Werte.GetProperty("buch_nach_monaten").GetInt32()), "geld/buch", m.Wer, m.Nr);
        }
    }

    public void MedienFertig(int vertragNr, int einnahmen)
    {
        if (einnahmen < 0) throw new ArgumentOutOfRangeException(nameof(einnahmen));
        if (!_medien.Remove(vertragNr, out var m) || _geld.Finde(m.Wer) is not { } g) return;
        var d = R.D.GetProperty("geschichte");
        double mal = einnahmen / (double)Math.Max(1, m.Vorschuss);
        g.KletterNeu += m.Privat;       // ein Vorschuss zählt erst in dem Jahr, in dem das Buch fertig ist (P271)
        // Den Rest gibt es in den zwölf Monaten nach dem Erscheinen
        int rest = Math.Max(0, einnahmen - m.Vorschuss);
        for (int i = 1; i <= 4 && rest > 0; i++) Merke(K.Heute.AddMonths(3 * i), "geld/tantieme", m.Wer, i < 4 ? rest / 4 : rest - rest / 4 * 3, Woher(m.Was).ToString());
        bool flop = g.Verlag == Verlagsruf.Flop;
        if (mal < 1) g.Verlag = Verlagsruf.Flop;
        else if (flop && !m.MitGeschichte) { }      // erst eine gute Geschichte macht einen Flop vergessen
        else if (mal >= d.GetProperty("riesenerfolg_ab").GetDouble()) g.Verlag = Verlagsruf.Riesenerfolg;
        else if (mal >= d.GetProperty("erfolg_ab").GetDouble()) g.Verlag = g.Verlag switch { Verlagsruf.Riesenerfolg => Verlagsruf.Riesenerfolg, Verlagsruf.Erfolg or Verlagsruf.ZweiErfolge => Verlagsruf.ZweiErfolge, _ => Verlagsruf.Erfolg };
        Melde(new MedienErschienen(m.Wer, m.Was, einnahmen, mal));
    }

    /// <summary>Drei Jahre um und nichts geliefert: Er zahlt alles zurück, danach gilt dasselbe wie nach einem Flop.</summary>
    private void NichtGeliefert(Medienvertrag m)
    {
        _medien.Remove(m.Nr);
        if (_geld.Finde(m.Wer) is not { } g) return;
        g.Verlag = Verlagsruf.Flop;
        int offen = Math.Max(0, m.Vorschuss - m.Zurueck); Muss(m.Wer, offen, Zahlgrund.Sonstiges);
        if (IstSpieler(m.Wer) && K.SpielerLebt) Sage("nicht_geliefert_" + m.Was.ToString().ToLowerInvariant(), ("geld", offen));
    }
}
