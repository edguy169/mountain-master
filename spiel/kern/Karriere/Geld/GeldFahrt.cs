namespace MountainMaster.Kern.Karriere.Geld;

// Was eine Fahrt kostet, wer sie bezahlt und wann das Geld da sein muss (P142, P149, P162, P217, P247)
public sealed partial class Geldthema
{
    private readonly SortedDictionary<int, Fahrtkasse> _kassen = new();

    partial void VerbindeFahrt()
    {
        Auf<FahrtGeplant>(m =>
        {
            var f = m.Fahrt;
            if (f.Art == Fahrtart.Klettergarten) return;
            Kasse(f.Nr);
            PlaneGeld(f);
            MerkeFrist(f);
        });
        // Verschiebt sich die Fahrt, verschieben sich Zahltag und Förderung mit (REDWM 3 und 5)
        Auf<FahrtVerschoben>(m => { if (m.Fahrt.Stand != Fahrtstand.Geplant || !_kassen.TryGetValue(m.Fahrt.Nr, out var k)) return; if (!k.Bezahlt) MerkeFrist(m.Fahrt); FoerderungZiehtMit(m.Fahrt, k); });
        Faellig("geld/frist", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.Geplant } f && (Frist(f) <= K.Heute) && (v.Angabe != "letzte" || f.Abreise <= K.Heute.AddDays(1))) MussStehen(f, v.Angabe == "letzte"); });
        Auf<NichtDabei>(m => { LohnZurueck(m.Fahrt, m.Wer); Zurueck(m.Fahrt, m.Wer); GutschriftZurueck(m.Fahrt, m.Wer); VersicherungZurueck(m.Fahrt, m.Wer); BleibtAllein(m.Fahrt); });
        Auf<FahrtGeplatzt>(m =>
        {
            var leute = m.Fahrt.Leute.ToArray(); foreach (int w in leute) LohnZurueck(m.Fahrt, w); foreach (int w in leute) { Zurueck(m.Fahrt, w); GutschriftZurueck(m.Fahrt, w); VersicherungZurueck(m.Fahrt, w); }
            if (_kassen.TryGetValue(m.Fahrt.Nr, out var k)) { if (k.Bezahlt) k.Lege(0, (int)Math.Round(k.Topf.Where(z => z.Wer == 0).Sum(z => z.Betrag - z.Rest) * (1 - WegAnteil(Kosten(m.Fahrt, k))))); TopfZurueck(m.Fahrt, k, m.Grund); _kassen.Remove(m.Fahrt.Nr); }
        });
        Auf<FahrtBeginnt>(m => { foreach (int w in m.Fahrt.Leute) MeldetAenderung(w, m.Fahrt); if (_kassen.TryGetValue(m.Fahrt.Nr, out var k)) k.Gespart.Clear(); });
        Auf<FahrtBeginnt>(m => { if (!_kassen.TryGetValue(m.Fahrt.Nr, out var k)) return; if (SchonBezahlt(m.Fahrt, k)) return; FuelleVertraege(m.Fahrt, k); foreach (int w in m.Fahrt.Leute) if (_geld.Finde(w) is { } g && !k.Gezahlt.ContainsKey(w)) Zahlt(m.Fahrt, k, w, g, Teile(m.Fahrt, k)); });
        Auf<FahrtVorbei>(m =>
        {
            if (!_kassen.Remove(m.Fahrt.Nr, out var k)) return;
            TopfZurueck(m.Fahrt, k, null);
            Filmtage(m.Fahrt);
            foreach (int w in m.Fahrt.Leute) if (k.Beitrag.TryGetValue(w, out var b) && b.Art == Beitragsart.Pro && _geld.Finde(w) is not null) Bekomme(w, b.Betrag, Einnahme.Sonstiges);
        });
    }

    /// <summary>Ist der Film schon verkauft, zahlt der Sender jedem Kameramann im Team 50 M am Tag (P144). Der Leiter bekommt den Vorschuss, nicht den Tageslohn.</summary>
    private void Filmtage(Fahrt f)
    {
        if (!_medien.Values.Any(m => m.Fahrt == f.Nr && m.Was == Medium.Film)) return;
        int tage = Math.Max(1, K.Heute.DayNumber - f.Abreise.DayNumber), amTag = R.D.GetProperty("geschichte").GetProperty("kameramann_am_tag").GetInt32();
        foreach (int w in f.Leute) if (w != f.Leiter && _geld.Finde(w) is not null && K.Bestand.Lebt(w) && Beruf(w) == Berufe.Kamera) Bekomme(w, tage * amTag, Einnahme.Film);
    }

    public int Flugpreis => Flug(K.Heute.Year);
    private int Flug(int jahr) => (int)K.Zeit.Kleinflugzeug(jahr);
    public int EssenAmTag => R.D.GetProperty("fahrt").GetProperty("essen_je_tag").GetInt32();
    public int? BezahlteFluege(int fahrtNr) => _kassen.TryGetValue(fahrtNr, out var k) ? k.Fluege : null;
    /// <summary>Lassen sie Nachschub einfliegen? Beim Planen zählt der Entwurf, danach die Fahrt, und sonst, ob es Tage spart.</summary>
    private bool OhneNachschub(string ziel, DateOnly abreise, int leute) => K.Zeit.NachschubImEntwurf(ziel) is { } e ? !e : Abenteuerfahrt(ziel, abreise)?.OhneNachschub ?? !K.Kern.NachschubLohnt(ziel, abreise.Year, leute);
    private Fahrt? Abenteuerfahrt(string ziel, DateOnly abreise) => K.Fahrten.Alle.FirstOrDefault(f => f.Ziel == ziel && f.Abreise == abreise && f.Stand == Fahrtstand.Geplant);
    private int NachschubKosten(string ziel, DateOnly abreise, int leute) => !Karriereregeln.IstAbenteuer(ziel) || K.Kern.Nachschubfluege(ziel, abreise.Year) is not (> 0 and var n) || OhneNachschub(ziel, abreise, leute) ? 0 : n * Flug(abreise.Year);
    public int NachschubVerzichtbar(string ziel, DateOnly abreise, int leute) => K.Zeit.NachschubImEntwurf(ziel) is not null || Abenteuerfahrt(ziel, abreise) is { } f && IstSpieler(f.Leiter) ? 0 : NachschubKosten(ziel, abreise, leute) / Math.Max(1, leute);
    public void TeileUnterwegs(IReadOnlyList<int> wer, double betrag, Zahlgrund wofuer, Einnahme woher)
    {
        if (Math.Abs(betrag) < .5) return; var da = wer.Where(w => K.Bestand.Lebt(w) && _geld.Finde(w) is not null && (K.Fahrten.Laufende(w) is { } f ? !ReiseFrei(f.Nr, w) : !ImKader(w))).ToArray();
        foreach (int w in da) if (betrag > 0) Muss(w, (int)Math.Ceiling(betrag / da.Length), wofuer); else Bekomme(w, (int)(-betrag / da.Length), woher);
    }

    public int Zeltpreis => (int)Math.Round(R.InStufen("material", K.Heute.Year));
    public void ZahlenZelt(Fahrt f) { int m = Zeltpreis; foreach (int w in f.Leute) if (_geld.Finde(w) is not null && K.Bestand.Lebt(w) && !ReiseFrei(f.Nr, w)) Muss(w, m, Zahlgrund.Ausruestung); }

    private void MerkeFrist(Fahrt f) { var frist = Frist(f); Merke(frist > K.Heute ? frist : K.Heute, "geld/frist", 0, f.Nr); }
    /// <summary>An diesem Tag muss das ganze Geld da sein (P247). ANNAHME: bei Expeditionen 60 Tage vorher, bei Touren eine Woche.</summary>
    private DateOnly Frist(Fahrt f) => f.Abreise.AddDays(-R.D.GetProperty("fahrt").GetProperty("frist_tage").GetProperty(f.Art == Fahrtart.Tour ? "tour" : "expedition").GetInt32());

    /// <summary>Wer spät plant, zahlt sofort. In der Vergangenheit liegt der Tag nie (WM-NACHFIX, 5E N9).</summary>
    public DateOnly Zahltag(Fahrt f) => Frist(f) is var frist && frist > K.Heute ? frist : K.Heute;
    public bool IstBezahlt(int fahrtNr) => _kassen.TryGetValue(fahrtNr, out var k) && k.Bezahlt;
    public bool ReiseFrei(int fahrtNr, int wer) => ImKader(wer) || _kassen.TryGetValue(fahrtNr, out var k) && Umsonst(k, wer);      // für den Kader zahlt der Staat alles
    public Reisezahler WerZahltReise(int fahrtNr, int wer) => ImKader(wer) ? Reisezahler.Staat : ReiseFrei(fahrtNr, wer) ? K.Expeditionen.Firmenfahrt(fahrtNr) ? Reisezahler.Firma : Reisezahler.Expedition : K.Leute.Startexpedition(fahrtNr) is not null ? Reisezahler.Expedition : Reisezahler.Selbst;
    public int AusDerKasse(int fahrtNr) => _kassen.TryGetValue(fahrtNr, out var k) && k.Bezahlt && K.Fahrten.Finde(fahrtNr) is { } f ? ReisenAusDerKasse(f, k) + (f.Stand == Fahrtstand.Geplant ? Kosten(f, k).Summe : 0) : 0;
    public void KasseBuchtUm(int fahrtNr, int mehr)
    {
        if (!_kassen.TryGetValue(fahrtNr, out var k) || K.Fahrten.Finde(fahrtNr) is not { } f) return; if (mehr < 0) { GibZurueck(k, 0, -mehr, false); return; } int rest = mehr - k.Nimm(0, mehr); if (rest > 0 && _geld.Finde(f.Leiter) is not null) Buche(f.Leiter, -rest, nameof(Zahlgrund.Reise));
    }
    public double Lebenskosten(string land, int jahr) => R.Lebenskosten(land, jahr);

    // ---- Was es kostet ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// ANNAHME: Eine Expedition kostet wie der kleine 7.000er aus dem Konzept (geld_probe): je Kopf fünf Einheiten Material, 2,5 Medizin, 500 M Träger und 20 kg Übergepäck, dazu eine Funkstation und zwei Handgeräte.
    /// Alles andere, etwa Hochträger und Sauerstoff, sagt Thema 5 mit SetzeKosten. Eine Tour kostet nur das Essen.
    /// </summary>
    public Fahrtkosten Kosten(int leiter, string ziel, Fahrtart art, int leute, DateOnly abreise, int bergtage, Aufstellung? plan = null)
    {
        var d = R.D.GetProperty("fahrt");
        int jahr = abreise.Year;
        var l = new List<Kostenposten>();
        int essen = d.GetProperty("essen_je_tag").GetInt32() * bergtage;
        // Auch Hochträger und die Leute im Basislager essen, brauchen Zelte und lassen ihr Gepäck hintragen (P243). Damit kommt die Belagerung am Everest auf die 127.000 M aus dem Konzept
        int posten = plan?.Posten ?? 0, traeger = plan?.HochtraegerZahl ?? 0, alle = leute + posten + traeger;
        l.Add(new(Zahlgrund.Essen, essen * (art == Fahrtart.Expedition ? alle : leute)));
        var g = K.Expeditionen.Genehmigung(leiter, ziel, abreise, leute, plan?.HochtraegerZahl ?? 0);
        int gebuehr = K.Expeditionen.Zusage(leiter, ziel, "", abreise, leute, bergtage) is { Grund: "" } zu ? zu.Anteil : g.Preis; if (gebuehr > 0) l.Add(new(Zahlgrund.Genehmigung, gebuehr));
        if (K.Expeditionen.FuehrerFehlt(ziel, abreise, Array.Empty<int>())) l.Add(new(Zahlgrund.Traeger, FuehrerVorOrt(ziel, abreise, bergtage)));
        // Den Wetterbericht im Radio oder einen eigenen Wetterdienst zahlt man für jeden Tag am Berg (P80)
        int wetter = art is Fahrtart.Klettergarten or Fahrtart.Abenteuer ? 0 : (int)Math.Round(bergtage * K.Expeditionen.Wetterkosten(plan?.Wetter ?? K.Expeditionen.Wettervorschlag(leiter, leute, plan?.Art ?? Expeditionsart.Alpinstil), jahr)); if (wetter > 0) l.Add(new(Zahlgrund.Wetter, wetter));
        // Auch auf einem Abenteuer schläft jeder im Zelt, das kostet so viel wie ein Schlafplatz im Lager
        if (art == Fahrtart.Abenteuer) l.Add(new(Zahlgrund.Ausruestung, (int)Math.Round(leute * R.InStufen("material", jahr))));
        // Wohin sie auf dem Eis Nachschub bestellen, fliegt einmal ein Kleinflugzeug (NACHSCHUB)
        if (art == Fahrtart.Abenteuer && NachschubKosten(ziel, abreise, leute) is > 0 and var fluege) l.Add(new(Zahlgrund.Nachschub, fluege));
        // In die Wüste kaufen sie vorher Kamele, und am Ende gibt es die Hälfte zurück (P349)
        if (art == Fahrtart.Abenteuer && Karriereregeln.IstAbenteuer(ziel) && K.Kern.Abenteuerplan(ziel, jahr, leute).Kamele is > 0 and var kamele) l.Add(new(Zahlgrund.Sonstiges, (int)(kamele * K.Kern.Abenteuerregeln.KamelKauf)));
        if (art != Fahrtart.Expedition) return new Fahrtkosten(l, essen);
        double P(string n) => R.InStufen(n, jahr);
        double material = d.GetProperty("material_je_kopf").GetDouble() * P("material") + d.GetProperty("medizin_je_kopf").GetDouble() * P("medizin");
        double fracht = d.GetProperty("uebergepaeck_kg").GetDouble() / 4 * K.Zeit.Fracht(leiter, ziel, abreise, false).JeKg;
        bool krieg = K.Zeit.Sicherheit(ziel, abreise) == Unsicherheit.Krieg; var x = Expeditionen.Expeditionsregeln.Von(K.Regeln);
        // Was vom letzten Mal schon da ist, muss niemand neu kaufen (P245)
        var (da, hinbringen) = plan is null ? (0, 0) : K.Expeditionen.MaterialDa(leiter, ziel, plan);
        l.Add(new(Zahlgrund.Ausruestung, (int)Math.Round(material * alle - da * d.GetProperty("material_je_kopf").GetDouble() * P("material") * (leute + traeger) + P("funkstation") + d.GetProperty("handgeraete").GetInt32() * P("handgeraet") + traeger * x.HochtraegerAusruestung + (plan?.Flaschen ?? 0) * x.Flasche(jahr))));
        // Mit Krieg in der Gegend kosten Träger das Doppelte (P76)
        // Wo es Tragtiere gibt, mietet jeder Leiter welche, mit Yaks spart man ein Drittel (P349)
        var tier = K.Zeit.Anmarsch(ziel, jahr).Tier; double mitTieren = K.Kern.Marschregeln.KostenMal(tier);
        // Nimmt der Leiter weniger Tiere, als etwas zu tragen hätten, spart er nur den Teil davon
        if (plan?.Tiere is { } tiere && tier != Leiten.Tragtier.Keins && K.Kern.Marschregeln.Kolonne(K.Kern.Marschregeln.KgJeKopf * alle, tier, int.MaxValue).Tiere is > 0 and var hoechstens) mitTieren = 1 - (1 - mitTieren) * Math.Min(1, tiere / (double)hoechstens);
        int tragen = (int)Math.Round(d.GetProperty("traeger_je_kopf").GetDouble() * mitTieren * alle * (krieg ? 2 : 1)), geflogen = 0;
        if (K.Zeit.Materialflug(leiter, ziel, abreise, K.Kern.Marschregeln.KgJeKopf * alle, tragen) is { An: true } mf) (tragen, geflogen) = (tragen - mf.Spart, mf.Preis);
        l.Add(new(Zahlgrund.Traeger, tragen + (plan is null ? 0 : (int)Math.Round(plan.Hochtraeger.Select((n, i) => n * K.Kern.Hochtraegerregeln.AmTag((Hochtraegerstufe)i)).Sum() * bergtage * (krieg ? 2 : 1)))));
        l.Add(new(Zahlgrund.Reise, Math.Max(0, (int)Math.Round(fracht * leute) + K.Zeit.GepaeckMehr(leiter, ziel, abreise, fracht, leute)) + geflogen + hinbringen + (posten == 0 ? 0 : (int)Math.Round(posten * (fracht + K.Zeit.Reise(leiter, ziel, abreise).Kosten)))));
        return new Fahrtkosten(l, (int)Math.Round(essen + material + fracht));
    }

    private Fahrtkosten Kosten(Fahrt f, Fahrtkasse k)
    {
        if (K.Expeditionen.Firmenfahrt(f.Nr)) return new Fahrtkosten(Array.Empty<Kostenposten>(), 0);      // die Firma zahlt Reise, Genehmigung und Ausrüstung (P166)
        var x = Kosten(f.Leiter, f.Ziel, f.Art, Math.Max(1, f.Leute.Count), f.Abreise, f.BergBis.DayNumber - f.BergAb.DayNumber + 1, f.Art == Fahrtart.Expedition ? K.Expeditionen.Von(f.Nr) : null);
        // Ist selbst ein Bergführer dabei, braucht es keinen von dort
        if (x.Posten.Any(p => p.Was == Zahlgrund.Traeger) && K.Expeditionen.FuehrerFehlt(f.Ziel, f.Abreise, Array.Empty<int>()) && !K.Expeditionen.FuehrerFehlt(f.Ziel, f.Abreise, f.Leute)) { int weg = FuehrerVorOrt(f.Ziel, f.Abreise, f.BergBis.DayNumber - f.BergAb.DayNumber + 1); bool schon = false; x = new Fahrtkosten(x.Posten.Where(p => { if (schon || p.Was != Zahlgrund.Traeger || p.Betrag != weg) return true; schon = true; return false; }).ToArray(), x.Selbstkosten); }
        return k.Genauer.Count == 0 ? x : new Fahrtkosten(x.Posten.Where(p => !k.Genauer.ContainsKey(p.Was)).Concat(k.Genauer.Select(g => new Kostenposten(g.Key, g.Value))).ToArray(), x.Selbstkosten);
    }

    public void SetzeKosten(int fahrtNr, Zahlgrund was, int betrag) { if (Kasse(fahrtNr) is { } k) k.Genauer[was] = betrag; }
    /// <summary>Die Kasse einer Fahrt. Wer sie eben erst geplant hat, macht die Beiträge aus, bevor die Meldung davon ankommt.</summary>
    private Fahrtkasse? Kasse(int nr) { if (_kassen.TryGetValue(nr, out var k)) return k; return K.Fahrten.Finde(nr) is { Stand: Fahrtstand.Geplant } f && f.Art != Fahrtart.Klettergarten ? _kassen[nr] = new Fahrtkasse { Nr = nr } : null; }
    public void SetzeBeitrag(int fahrtNr, int wer, Beitragsart art, int betrag = 0) { if (Kasse(fahrtNr) is { } k) k.Beitrag[wer] = (art, betrag); }

    /// <summary>
    /// So rechnet der Leiter (P149): Ohne Geldgeber wird geteilt. Sonst zahlen die Geber zuerst, dann alle bis zu ihren Selbstkosten, dann höchstens zwei Gäste, und den Rest teilen sich die Zahler.
    /// </summary>
    public static Aufteilung Teile(int kosten, int vonGebern, int fuerPros, int zahler, int selbstkosten, bool basislager, int gastHoechstens = 10000, int gaesteHoechstens = 2)
    {
        int fehlt = kosten + fuerPros - vonGebern;
        if (fehlt <= 0 || zahler == 0) return new Aufteilung(0, 0, 0);
        double je = fehlt / (double)zahler;
        if (vonGebern == 0 || je <= selbstkosten) return new Aufteilung((int)Math.Ceiling(je), 0, 0);
        if (!basislager) return new Aufteilung((int)Math.Ceiling(je), 0, 0);
        int rest = fehlt - selbstkosten * zahler;
        int gaeste = Math.Min(gaesteHoechstens, (int)Math.Ceiling(rest / (double)gastHoechstens)), vomGast = Math.Min(gastHoechstens, (int)Math.Ceiling(rest / (double)gaeste));
        return new Aufteilung((int)Math.Ceiling((fehlt - gaeste * vomGast) / (double)zahler), gaeste, vomGast);
    }

    /// <summary>Wer eingeladen ist oder bezahlt wird, zahlt auch seine Reise nicht. Die kommt aus der Kasse (P149).</summary>
    private static bool Umsonst(Fahrtkasse k, int wer) => k.Beitrag.TryGetValue(wer, out var b) && b.Art is Beitragsart.Eingeladen or Beitragsart.Pro;
    private int ReisenAusDerKasse(Fahrt f, Fahrtkasse k) => f.Leute.Where(w => Umsonst(k, w) && !ImKader(w)).Sum(w => K.Zeit.Reisekosten(f, w));
    /// <summary>Was jeder in die Kasse zahlt, ohne seine eigene Reise und Ausrüstung.</summary>
    private SortedDictionary<int, int> Teile(Fahrt f, Fahrtkasse k)
    {
        var kosten = Kosten(f, k);
        Beitragsart Art(int w) => k.Beitrag.TryGetValue(w, out var b) ? b.Art : Beitragsart.Geteilt;
        int pros = f.Leute.Where(w => Art(w) == Beitragsart.Pro).Sum(w => k.Beitrag[w].Betrag);
        var gaeste = f.Leute.Where(w => Art(w) == Beitragsart.Gast).ToArray();
        int zahler = f.Leute.Count(w => Art(w) is Beitragsart.Geteilt or Beitragsart.Selbstkosten), geber = k.Topf.Where(z => z.Wer == 0).Sum(z => z.Betrag) + gaeste.Length * kosten.Selbstkosten;
        int fehlt = Math.Max(0, kosten.Summe + pros + ReisenAusDerKasse(f, k) - geber), jeGast = gaeste.Length == 0 ? 0 : fehlt / gaeste.Length;
        var aus = new SortedDictionary<int, int>();
        foreach (int w in gaeste) { int n = Math.Min(jeGast, k.Beitrag[w].Betrag); aus[w] = kosten.Selbstkosten + n; fehlt -= n; }
        foreach (int w in f.Leute) if (Art(w) is Beitragsart.Eingeladen or Beitragsart.Pro) aus[w] = 0; else if (Art(w) != Beitragsart.Gast) aus[w] = (int)Math.Ceiling(fehlt / (double)Math.Max(1, zahler));
        return aus;
    }

    // ---- Reicht es? ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Alles, was er für diese Fahrt aufbringen kann: Erspartes, der eigene Beitrag aus Verträgen und der Kredit, den er sich traut.</summary>
    private int Aufbringen(int wer, string ziel, Fahrtart art, int fahrtNr = 0)
    {
        int da = Konto(wer); if (fahrtNr > 0 && K.Beziehungen.FuerDieFahrt(wer, fahrtNr) is { } nur) da = Math.Min(da, nur);
        // Für Training und normale Touren nimmt niemand Kredit auf (P220). ANNAHME: Jede Expedition ist ein großes Projekt
        bool traum = K.Planung.Lebenstraum(wer)?.Berg == ziel;
        if ((art == Fahrtart.Expedition || traum) && !IstSpieler(wer)) da += TrautSichKredit(wer, traum);
        return da;
    }

    public bool KannBezahlen(int wer, string ziel, Fahrtart art, int leute, DateOnly abreise, int bergtage, Aufstellung? plan = null)
    {
        if (art == Fahrtart.Klettergarten || ImKader(wer)) return true;
        var r = K.Zeit.Reise(wer, ziel, abreise);
        int lohn = Berechne(wer, _geld[wer], abreise, abreise.AddDays(r.TageHin + bergtage + r.TageZurueck - 1)).Verlust;
        int braucht = Kosten(wer, ziel, art, leute, abreise, bergtage, plan).Summe / Math.Max(1, leute) + r.Kosten + FehlendeAusruestung(wer, ziel, art) + lohn;
        int da = Aufbringen(wer, ziel, art) + VertragsbeitragFuer(wer, ziel, abreise.Year);
        return da >= braucht || art == Fahrtart.Expedition && !IstSpieler(wer) && da + Hoffnung(wer, ziel, braucht * leute, leute, abreise) / Math.Max(1, leute) >= braucht;
    }

    /// <summary>
    /// Expeditionen, die schon vor 1963 bezahlt waren (P230), kosten niemanden mehr etwas, auch die Reise nicht.
    /// Das gilt für alle zwanzig, auch wo wie am Baltoro Kangri nur der Antrag noch läuft (RED3-K, R21).
    /// </summary>
    private bool SchonBezahlt(Fahrt f, Fahrtkasse k)
    {
        if (K.Leute.Startexpedition(f.Nr) is null) return false;
        if (!k.Topf.Any(z => z.Geber == "start"))
        {
            int reise = f.Leute.Sum(w => K.Zeit.Reise(w, f.Ziel, f.Abreise).Kosten);
            k.Topf.Add(new Zuschuss { Geber = "start", Betrag = reise, Rest = reise });
        }
        foreach (int w in f.Leute)
        {
            if (_geld.Finde(w) is not { } g || !k.Gezahlt.TryAdd(w, (0, 0))) continue;
            foreach (string t in Braucht(w, f.Ziel, f.Route, f.Art)) if (Bestes(g, t, Ort(f.Ziel)) is null && R.Ausruestung.Teil(t).Modelle.LastOrDefault(m => m.GibtEs(K.Heute.Year)) is { } neu) Bekommt(g, neu.Id, 0, true, false);
        }
        return k.Bezahlt = true;
    }

    /// <summary>Der Tag, an dem das Geld da sein muss. Wer nicht zahlen kann, fährt nicht mit, und die anderen rechnen neu.</summary>
    private void MussStehen(Fahrt f, bool letzte)
    {
        if (!_kassen.TryGetValue(f.Nr, out var k)) return;
        if (k.Bezahlt || SchonBezahlt(f, k)) return;
        // In ein Kriegsgebiet geben Geldgeber nichts. Was sie schon zugesagt hatten, ziehen sie zurück (P76)
        bool krieg = K.Zeit.Sicherheit(f.Ziel, f.Abreise) == Unsicherheit.Krieg; if (krieg && k.Topf.Count > 0) { TopfZurueck(f, k, Platzgrund.KeineGenehmigung); k.Topf.Clear(); if (f.Leute.Contains(K.Spieler) && K.SpielerLebt) K.Halte(Anhaltegrund.GeldAus, K.Spieler, TextRef.Von("karriere_expeditionen.geber_weg", ("ziel", K.Regeln.Berge[f.Ziel].Name))); }
        if (!krieg) FuelleVertraege(f, k);
        while (f.Stand == Fahrtstand.Geplant)
        {
            var teile = Teile(f, k);
            int wer = 0, fehlt = 0;
            foreach (int w in f.Leute)
            {
                if (k.Gezahlt.ContainsKey(w) || ImKader(w)) continue;
                int r = Umsonst(k, w) ? 0 : K.Zeit.Reise(w, f.Ziel, f.Abreise).Kosten, braucht = teile[w] + r - k.NurFuer(w);
                // Der verlorene Lohn zählt genauso wie Reise und Träger (P218)
                foreach (var x in _geld[w].Frei) if (x.Fahrt == f.Nr && !IstSpieler(w)) braucht += x.Verlust;
                if (braucht > 0 && Aufbringen(w, f.Ziel, f.Art, f.Nr) is var da && da < braucht) { (wer, fehlt) = (w, braucht - da); break; }
            }
            if (wer == 0) break;
            // Ohne die Flüge reicht es vielleicht doch. Führt der Spieler, entscheidet er das selbst
            if (f.Art == Fahrtart.Abenteuer && !f.OhneNachschub && !IstSpieler(f.Leiter) && fehlt <= NachschubKosten(f.Ziel, f.Abreise, f.Leute.Count) / f.Leute.Count) { K.Fahrten.StelleNachschub(f, true); continue; }
            Melde(new GeldFehlt(wer, f, fehlt));
            if (IstSpieler(wer) && !letzte && f.Abreise.AddDays(-1) > K.Heute)
            {
                K.Halte(Anhaltegrund.GeldAus, wer);
                Merke(f.Abreise.AddDays(-1), "geld/frist", 0, f.Nr, "letzte");
                return;
            }
            K.Fahrten.Heraus(f, wer, Ausfallgrund.KeinGeld);
        }
        if (f.Stand != Fahrtstand.Geplant) return;
        k.Bezahlt = true; if (f.Art == Fahrtart.Abenteuer) k.Fluege = NachschubKosten(f.Ziel, f.Abreise, f.Leute.Count) / Math.Max(1, Flug(f.Abreise.Year));
        var fertig = Teile(f, k);
        foreach (int w in f.Leute) if (!k.Gezahlt.ContainsKey(w)) Zahlt(f, k, w, _geld[w], fertig);
    }

    private void Zahlt(Fahrt f, Fahrtkasse k, int wer, Geldstand g, SortedDictionary<int, int> teile)
    {
        int m = teile.GetValueOrDefault(wer);
        if (!ImKader(wer))      // für den Kader zahlt der Staat alles
        {
            var kosten = Kosten(f, k);
            int reise = Umsonst(k, wer) ? 0 : K.Zeit.Reise(wer, f.Ziel, f.Abreise).Kosten, verlust = g.Frei.Where(x => x.Fahrt == f.Nr && !x.Bezahlt).Sum(x => x.Verlust);
            int ausVertrag = Math.Min(m, k.NurFuer(wer));
            if (ausVertrag > 0) k.AusVertrag[wer] = k.Nimm(wer, ausVertrag);
            // Erst Erspartes, dann der Kredit (P251)
            int fehlt = m - ausVertrag + reise + verlust - Konto(wer);
            if (fehlt > 0 && !IstSpieler(wer) && f.Art != Fahrtart.Tour) NimmKredit(wer, Math.Min(fehlt, Kreditrahmen(wer).FirstOrDefault(x => x.Jahre == 5)?.Hoechstens ?? 0), 5);
            double weg = WegAnteil(kosten);
            int eigen = m - ausVertrag;
            if (IstSpieler(wer)) { int rest = eigen; foreach (var p in kosten.Posten) { int x = p == kosten.Posten[^1] ? rest : Math.Min(rest, (int)Math.Round(eigen * (p.Betrag / (double)Math.Max(1, kosten.Summe)))); Buche(wer, -x, p.Was.ToString()); rest -= x; } }
            else Buche(wer, -eigen, nameof(Zahlgrund.Traeger));
            k.Gezahlt[wer] = (eigen, (int)Math.Round(eigen * weg));
            if (IstSpieler(wer)) FragtNachVersicherung(f); else if (SichertSichAb(Wer(wer))) VersichereEhrlich(wer, f);
        }
        else k.Gezahlt[wer] = (0, 0);
        // Den Teil, den Geldgeber zahlen, nimmt sich die Kasse aus dem Topf
        if (wer == f.Leiter) k.Nimm(0, Math.Max(0, Kosten(f, k).Summe + ReisenAusDerKasse(f, k) - teile.Values.Sum()));
        if (!IstSpieler(wer)) Ruestet(wer, g, f);
    }

    /// <summary>
    /// Ein bezahlter Mitfahrer fährt doch nicht. Sein Lohn und seine Reise waren schon eingesammelt und gehen an die zurück, die sie bezahlt haben, auch die Reise von einem Eingeladenen (REDWM 39).
    /// Die Geldgeber zahlen zuerst, deshalb bekommen zuerst die Leute etwas zurück, und was darüber hinausgeht, kommt in den Topf.
    /// </summary>
    private void LohnZurueck(Fahrt f, int wer)
    {
        if (!_kassen.TryGetValue(f.Nr, out var k) || !k.Gezahlt.ContainsKey(wer) || !Umsonst(k, wer)) return; var (art, lohn) = k.Beitrag[wer]; GibZurueck(k, wer, (art == Beitragsart.Pro ? lohn : 0) + (ImKader(wer) ? 0 : K.Zeit.Reisekosten(f, wer)), false);
    }
    /// <summary>Etwas, das schon bezahlt war, kommt zurück. Jeder bekommt seinen Teil, und was darüber hinausgeht, war von den Geldgebern und kommt in den Topf.</summary>
    /// <param name="verloren">Es war der Teil, der bei einer Absage weg gewesen wäre, etwa die Gebühr.</param>
    private void GibZurueck(Fahrtkasse k, int ausser, int frei, bool verloren)
    {
        var zahler = k.Gezahlt.Where(z => z.Key != ausser && z.Value.Betrag > 0 && _geld.Finde(z.Key) is not null).ToArray(); int alle = zahler.Sum(z => z.Value.Betrag), zurueck = Math.Min(frei, alle), offen = zurueck;
        for (int i = 0; i < zahler.Length; i++)
        {
            var (w, z) = zahler[i]; int x = i == zahler.Length - 1 ? Math.Min(offen, z.Betrag) : (int)(zurueck * (long)z.Betrag / alle); offen -= x; Buche(w, x, nameof(Einnahme.Zurueck)); k.Gezahlt[w] = (z.Betrag - x, verloren ? Math.Max(0, z.Weg - x) : (int)Math.Round(z.Weg * ((z.Betrag - x) / (double)z.Betrag)));
        }
        k.Lege(0, frei - zurueck + offen);
    }
    public void GebuehrZurueck(int fahrtNr, int gebuehr, int umgebucht)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { } f) return; if (umgebucht > 0 && _geld.Finde(f.Leiter) is not null && !ImKader(f.Leiter)) Bekomme(f.Leiter, umgebucht, Einnahme.Zurueck); if (!_kassen.TryGetValue(fahrtNr, out var k)) return;
        // Vor dem Zahltag hat sie noch niemand bezahlt, sie steht nur in der Rechnung
        if (k.Bezahlt && gebuehr > 0) GibZurueck(k, 0, gebuehr, true); k.Genauer.Remove(Zahlgrund.Genehmigung);
    }

    /// <summary>Wer von unterwegs gleich weiterzieht, spart eine Heimreise. Platzt das neue Ziel, muss er sie doch bezahlen (REDWM 40).</summary>
    public void SpartHeimreise(int fahrtNr, int wer, int betrag) { if (betrag <= 0) return; Bekomme(wer, betrag, Einnahme.Zurueck); if (Kasse(fahrtNr) is { } k) k.Gespart[wer] = betrag; }
    private void GutschriftZurueck(Fahrt f, int wer) { if (_kassen.TryGetValue(f.Nr, out var k) && k.Gespart.Remove(wer, out int m) && _geld.Finde(wer) is not null) Buche(wer, -m, nameof(Zahlgrund.Reise)); }
    /// <summary>Springen die anderen ab, hat keiner geschwindelt, der jetzt allein ist. Die Versicherung weiß davon.</summary>
    private void BleibtAllein(Fahrt f) { if (f.Leute.Count == 1 && _geld.Finde(f.Leute[0])?.Versichert is { } l && l.FindIndex(p => p.Fahrt == f.Nr) is >= 0 and var i) l[i] = l[i] with { Allein = true }; }

    /// <summary>Er fährt doch nicht. Träger, Fracht und Genehmigung sind weg, der Rest kommt zurück (P247).</summary>
    private void Zurueck(Fahrt f, int wer)
    {
        if (!_kassen.TryGetValue(f.Nr, out var k) || !k.Gezahlt.Remove(wer, out var z) || _geld.Finde(wer) is null) return;
        Buche(wer, z.Betrag - z.Weg, nameof(Einnahme.Zurueck));
        // Was sein Geldgeber bezahlt hat, geht im selben Verhältnis zurück in den Vertrag (RED3-C, Vermutung 1)
        if (k.AusVertrag.Remove(wer, out int v)) k.Lege(wer, (int)Math.Round(v * (1 - WegAnteil(Kosten(f, k)))));
    }

    /// <summary>Der Teil der Kosten, der bei einer Absage weg ist: Träger, Fracht und Genehmigung (P247).</summary>
    private static double WegAnteil(Fahrtkosten kosten) => kosten.Summe == 0 ? 0 : kosten.Posten.Where(p => p.Was is Zahlgrund.Traeger or Zahlgrund.Reise or Zahlgrund.Genehmigung or Zahlgrund.Nachschub).Sum(p => p.Betrag) / (double)kosten.Summe;

    /// <summary>Die schwerste Stelle im Fels und im Eis, so weit man es ohne Karte weiß.</summary>
    private (int Fels, int Eis) Schwerste(string ziel, string route)
    {
        Fernroute? r = null;
        foreach (var x in K.Fern.Routen(ziel))
        {
            if (route.Length > 0 ? x.Id != route : !x.Bekannt || x.InDerWand || x.Fels + x.Eis == 0) continue;
            if (r is null || Math.Max(x.Fels, x.Eis) < Math.Max(r.Fels, r.Eis)) r = x;
        }
        return (r?.Fels ?? 3, r?.Eis ?? (K.Regeln.Berge[ziel].Hoehe >= 3500 ? 3 : 0));
    }

    /// <summary>Was man aus dem Expeditionstopf bezahlen darf (P142). Miete, Auto, Raten und Leben gehören nie dazu.</summary>
    private static bool AusTopfErlaubt(Zahlgrund z) => z is Zahlgrund.Reise or Zahlgrund.Traeger or Zahlgrund.Genehmigung or Zahlgrund.Nachschub or Zahlgrund.Essen or Zahlgrund.Ausruestung or Zahlgrund.Versicherung;

    partial void PlaneGeld(Fahrt f);
    partial void TopfZurueck(Fahrt f, Fahrtkasse k, Platzgrund? geplatzt);
}
