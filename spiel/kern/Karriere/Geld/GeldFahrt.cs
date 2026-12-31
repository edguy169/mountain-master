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
            _kassen[f.Nr] = new Fahrtkasse { Nr = f.Nr };
            PlaneGeld(f);
            var frist = Frist(f);
            Merke(frist > K.Heute ? frist : K.Heute, "geld/frist", 0, f.Nr);
        });
        Faellig("geld/frist", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.Geplant } f) MussStehen(f, v.Angabe == "letzte"); });
        Auf<NichtDabei>(m => Zurueck(m.Fahrt, m.Wer));
        Auf<FahrtGeplatzt>(m =>
        {
            foreach (int w in m.Fahrt.Leute.ToArray()) Zurueck(m.Fahrt, w);
            if (_kassen.TryGetValue(m.Fahrt.Nr, out var k)) { if (k.Bezahlt) k.Lege(0, (int)Math.Round(k.Topf.Where(z => z.Wer == 0).Sum(z => z.Betrag - z.Rest) * (1 - WegAnteil(Kosten(m.Fahrt, k))))); TopfZurueck(m.Fahrt, k, m.Grund); _kassen.Remove(m.Fahrt.Nr); }
        });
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

    /// <summary>An diesem Tag muss das ganze Geld da sein (P247). ANNAHME: bei Expeditionen 60 Tage vorher, bei Touren eine Woche.</summary>
    private DateOnly Frist(Fahrt f) => f.Abreise.AddDays(-R.D.GetProperty("fahrt").GetProperty("frist_tage").GetProperty(f.Art == Fahrtart.Tour ? "tour" : "expedition").GetInt32());

    // ---- Was es kostet ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// ANNAHME: Eine Expedition kostet wie der kleine 7.000er aus dem Konzept (geld_probe): je Kopf fünf Einheiten Material, 2,5 Medizin, 500 M Träger und 20 kg Übergepäck, dazu eine Funkstation und zwei Handgeräte.
    /// Alles andere, etwa Hochträger und Sauerstoff, sagt Thema 5 mit SetzeKosten. Eine Tour kostet nur das Essen.
    /// </summary>
    public Fahrtkosten Kosten(int leiter, string ziel, Fahrtart art, int leute, DateOnly abreise, int bergtage)
    {
        var d = R.D.GetProperty("fahrt");
        int jahr = abreise.Year;
        var l = new List<Kostenposten>();
        int essen = d.GetProperty("essen_je_tag").GetInt32() * bergtage;
        l.Add(new(Zahlgrund.Essen, essen * leute));
        var g = K.Expeditionen.Genehmigung(ziel, abreise, leute);
        if (g.Preis > 0) l.Add(new(Zahlgrund.Genehmigung, g.Preis));
        if (art != Fahrtart.Expedition) return new Fahrtkosten(l, essen);
        double P(string n) => R.InStufen(n, jahr);
        double material = d.GetProperty("material_je_kopf").GetDouble() * P("material") + d.GetProperty("medizin_je_kopf").GetDouble() * P("medizin");
        double fracht = d.GetProperty("uebergepaeck_kg").GetDouble() / 4 * K.Zeit.Fracht(leiter, ziel, abreise, false).JeKg;
        l.Add(new(Zahlgrund.Ausruestung, (int)Math.Round(material * leute + P("funkstation") + d.GetProperty("handgeraete").GetInt32() * P("handgeraet"))));
        // Mit Krieg in der Gegend kosten Träger das Doppelte (P76)
        // Wo es Tragtiere gibt, mietet jeder Leiter welche, mit Yaks spart man ein Drittel (P349)
        double mitTieren = K.Kern.Marschregeln.KostenMal(K.Zeit.Anmarsch(ziel, jahr).Tier);
        l.Add(new(Zahlgrund.Traeger, (int)Math.Round(d.GetProperty("traeger_je_kopf").GetDouble() * mitTieren * leute * (K.Zeit.Sicherheit(ziel, abreise) == Unsicherheit.Krieg ? 2 : 1))));
        l.Add(new(Zahlgrund.Reise, (int)Math.Round(fracht * leute)));
        return new Fahrtkosten(l, (int)Math.Round(essen + material + fracht));
    }

    private Fahrtkosten Kosten(Fahrt f, Fahrtkasse k)
    {
        var x = Kosten(f.Leiter, f.Ziel, f.Art, Math.Max(1, f.Leute.Count), f.Abreise, f.BergBis.DayNumber - f.BergAb.DayNumber + 1);
        return k.Genauer.Count == 0 ? x : new Fahrtkosten(x.Posten.Where(p => !k.Genauer.ContainsKey(p.Was)).Concat(k.Genauer.Select(g => new Kostenposten(g.Key, g.Value))).ToArray(), x.Selbstkosten);
    }

    public void SetzeKosten(int fahrtNr, Zahlgrund was, int betrag) { if (_kassen.TryGetValue(fahrtNr, out var k)) k.Genauer[was] = betrag; }
    public void SetzeBeitrag(int fahrtNr, int wer, Beitragsart art, int betrag = 0) { if (_kassen.TryGetValue(fahrtNr, out var k)) k.Beitrag[wer] = (art, betrag); }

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

    /// <summary>Was jeder in die Kasse zahlt, ohne seine eigene Reise und Ausrüstung.</summary>
    private SortedDictionary<int, int> Teile(Fahrt f, Fahrtkasse k)
    {
        var kosten = Kosten(f, k);
        Beitragsart Art(int w) => k.Beitrag.TryGetValue(w, out var b) ? b.Art : Beitragsart.Geteilt;
        int pros = f.Leute.Where(w => Art(w) == Beitragsart.Pro).Sum(w => k.Beitrag[w].Betrag);
        var gaeste = f.Leute.Where(w => Art(w) == Beitragsart.Gast).ToArray();
        int zahler = f.Leute.Count(w => Art(w) is Beitragsart.Geteilt or Beitragsart.Selbstkosten), geber = k.Topf.Where(z => z.Wer == 0).Sum(z => z.Betrag) + gaeste.Length * kosten.Selbstkosten;
        int fehlt = Math.Max(0, kosten.Summe + pros - geber), jeGast = gaeste.Length == 0 ? 0 : fehlt / gaeste.Length;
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

    public bool KannBezahlen(int wer, string ziel, Fahrtart art, int leute, DateOnly abreise, int bergtage)
    {
        if (art == Fahrtart.Klettergarten || ImKader(wer)) return true;
        var r = K.Zeit.Reise(wer, ziel, abreise);
        int lohn = Berechne(wer, _geld[wer], abreise, abreise.AddDays(r.TageHin + bergtage + r.TageZurueck - 1)).Verlust;
        int braucht = Kosten(wer, ziel, art, leute, abreise, bergtage).Summe / Math.Max(1, leute) + r.Kosten + FehlendeAusruestung(wer, ziel, art) + lohn;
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
            foreach (string t in Braucht(w, f.Ziel, f.Route, f.Art)) if (Bestes(g, t) is null && R.Ausruestung.Teil(t).Modelle.LastOrDefault(m => m.GibtEs(K.Heute.Year)) is { } neu) Bekommt(g, neu.Id, 0, true, false);
        }
        return k.Bezahlt = true;
    }

    /// <summary>Der Tag, an dem das Geld da sein muss. Wer nicht zahlen kann, fährt nicht mit, und die anderen rechnen neu.</summary>
    private void MussStehen(Fahrt f, bool letzte)
    {
        if (!_kassen.TryGetValue(f.Nr, out var k)) return;
        if (SchonBezahlt(f, k)) return;
        FuelleVertraege(f, k);
        while (f.Stand == Fahrtstand.Geplant)
        {
            var teile = Teile(f, k);
            int wer = 0, fehlt = 0;
            foreach (int w in f.Leute)
            {
                if (k.Gezahlt.ContainsKey(w) || ImKader(w)) continue;
                int r = K.Zeit.Reise(w, f.Ziel, f.Abreise).Kosten, braucht = teile[w] + r - k.NurFuer(w);
                // Der verlorene Lohn zählt genauso wie Reise und Träger (P218)
                foreach (var x in _geld[w].Frei) if (x.Fahrt == f.Nr && !IstSpieler(w)) braucht += x.Verlust;
                if (braucht > 0 && Aufbringen(w, f.Ziel, f.Art, f.Nr) is var da && da < braucht) { (wer, fehlt) = (w, braucht - da); break; }
            }
            if (wer == 0) break;
            Melde(new GeldFehlt(wer, f, fehlt));
            if (IstSpieler(wer) && !letzte && f.Abreise.AddDays(-1) > K.Heute)
            {
                K.Halte(Anhaltegrund.GeldAus, wer);
                Merke(f.Abreise.AddDays(-1), "geld/frist", 0, f.Nr, "letzte");
                return;
            }
            K.Fahrten.Heraus(f, wer, Ausfallgrund.Abgesagt);
        }
        if (f.Stand != Fahrtstand.Geplant) return;
        k.Bezahlt = true;
        var fertig = Teile(f, k);
        foreach (int w in f.Leute) if (!k.Gezahlt.ContainsKey(w)) Zahlt(f, k, w, _geld[w], fertig);
    }

    private void Zahlt(Fahrt f, Fahrtkasse k, int wer, Geldstand g, SortedDictionary<int, int> teile)
    {
        int m = teile.GetValueOrDefault(wer);
        if (!ImKader(wer))      // für den Kader zahlt der Staat alles
        {
            var kosten = Kosten(f, k);
            int reise = K.Zeit.Reise(wer, f.Ziel, f.Abreise).Kosten, verlust = g.Frei.Where(x => x.Fahrt == f.Nr && !x.Bezahlt).Sum(x => x.Verlust);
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
            if (SichertSichAb(Wer(wer)) && !IstSpieler(wer)) { var (fels, eis) = Schwerste(f.Ziel, f.Route); Versichere(wer, f.Nr, Math.Max(fels, eis), f.Leute.Count == 1, false); }
        }
        else k.Gezahlt[wer] = (0, 0);
        // Den Teil, den Geldgeber zahlen, nimmt sich die Kasse aus dem Topf
        if (wer == f.Leiter) k.Nimm(0, Math.Max(0, Kosten(f, k).Summe - teile.Values.Sum()));
        if (!IstSpieler(wer)) Ruestet(wer, g, f);
    }

    /// <summary>Er fährt doch nicht. Träger, Fracht und Genehmigung sind weg, der Rest kommt zurück (P247).</summary>
    private void Zurueck(Fahrt f, int wer)
    {
        if (!_kassen.TryGetValue(f.Nr, out var k) || !k.Gezahlt.Remove(wer, out var z) || _geld.Finde(wer) is null) return;
        Buche(wer, z.Betrag - z.Weg, nameof(Einnahme.Zurueck));
        // Was sein Geldgeber bezahlt hat, geht im selben Verhältnis zurück in den Vertrag (RED3-C, Vermutung 1)
        if (k.AusVertrag.Remove(wer, out int v)) k.Lege(wer, (int)Math.Round(v * (1 - WegAnteil(Kosten(f, k)))));
    }

    /// <summary>Der Teil der Kosten, der bei einer Absage weg ist: Träger, Fracht und Genehmigung (P247).</summary>
    private static double WegAnteil(Fahrtkosten kosten) => kosten.Summe == 0 ? 0 : kosten.Posten.Where(p => p.Was is Zahlgrund.Traeger or Zahlgrund.Reise or Zahlgrund.Genehmigung).Sum(p => p.Betrag) / (double)kosten.Summe;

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
    private static bool AusTopfErlaubt(Zahlgrund z) => z is Zahlgrund.Reise or Zahlgrund.Traeger or Zahlgrund.Genehmigung or Zahlgrund.Essen or Zahlgrund.Ausruestung or Zahlgrund.Versicherung;

    partial void PlaneGeld(Fahrt f);
    partial void TopfZurueck(Fahrt f, Fahrtkasse k, Platzgrund? geplatzt);
}
