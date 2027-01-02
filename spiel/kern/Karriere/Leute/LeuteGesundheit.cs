using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>
/// Verletzt, krank, wieder gesund, und was für immer bleibt (P54, P65, P121, P210). Am Berg führt das der Körper des Kletterers, hier geht es zuhause weiter: Was heilt, wird jeden Tag
/// gleichmäßig weniger, deshalb reichen der erste Tag und die Dauer.
/// </summary>
public sealed partial class Leutethema
{
    private void VerbindeGesundheit()
    {
        Faellig("leute/gesund", v => { if (_krank.Finde(v.Wer) is { } g && g.KrankBis == Tag) WiederGesund(v.Wer, g); });
        Faellig("leute/heilt", v => Geheilt(v.Wer, (Zustandsart)v.Zahl));
        Faellig("leute/herz", v => HerzOderSchlaganfall(v.Wer, (Zustandsart)v.Zahl));
        Faellig("leute/verschleiss", v => VerschleissKommt(v.Wer, (int)v.Zahl));
        Faellig("leute/tod", v => StirbtImAlter(v.Wer));
        K.Fragen.BeiAntwort("leute/krankenhaus", (f, wahl) => { if (wahl == 1 && K.SpielerLebt) BleibtDaheim((Zustandsart)f.Zahl); });
        // Verletzt darf man los, aber nicht, ohne dass das Spiel vorher fragt (WM-FUNDE, S F15)
        Faellig("leute/verletzt_los", v => FragtObVerletztLos((int)v.Zahl)); Auf<FahrtGeplant>(m => MerkeFrage(m.Fahrt)); Auf<FahrtVerschoben>(m => MerkeFrage(m.Fahrt));
        K.Fragen.BeiAntwort("leute/verletzt_los", (q, wahl) => { if (wahl != 1 || K.Fahrten.Finde((int)q.Zahl) is not { Stand: Fahrtstand.Geplant } f || !f.Leute.Contains(K.Spieler)) return; if (f.Leiter == K.Spieler) K.Fahrten.SageAb(f, Platzgrund.Abgesagt); else K.Fahrten.Heraus(f, K.Spieler, Ausfallgrund.Abgesagt); });
        Auf<AmBergVerletzt>(m => VomBergVerletzt(m.Wer, m.Art, m.Stufe, m.Tage));
        // Sobald die Karte des Spielers steht, bekommen er und seine Leute ihre Körper aus der Welt
        Auf<KarteGewechselt>(_ => { if (K.SpielerAmBerg is { } f) K.Kern.KoerperAusDerWelt(f.Leute); });
        Auf<FahrtBeginnt>(m => { foreach (int w in m.Fahrt.Leute) if (_krank.Finde(w) is { Trauer: > 0 } g && GrossesProjekt(w, m.Fahrt)) g.Projekt = m.Fahrt.Nr; });
        Auf<FahrtVorbei>(m => { foreach (int w in m.Fahrt.Leute) if (K.Bestand.Lebt(w)) TrauerNachTour(w, m.Fahrt); if (m.Fahrt.Leute.Contains(K.Spieler) && K.Zeit.ImKrankenhaus(K.Spieler) is null) SagtWasIhmFehlt(); }); Auf<Zeit.InsKrankenhaus>(m => { if (m.Wer == K.Spieler) SagtWasIhmFehlt(); });
        Auf<Verletzt>(m => { if (m.Wer == K.Spieler && K.Fahrten.Laufende(m.Wer) is null) SagtWasIhmFehlt(); });
    }

    /// <summary>Zuhause erfährt der Spieler, was ihm fehlt und wie lange er nicht klettern kann (REDWM 24). Am Berg sagt es ihm sein Körper.</summary>
    private void SagtWasIhmFehlt()
    {
        if (!K.SpielerLebt || KrankBis(K.Spieler) is not { } bis || _krank.Finde(K.Spieler) is not { Leiden.Count: > 0 } g) return; var l = g.Leiden.OrderByDescending(x => x.Bis).ThenByDescending(x => x.Stufe).First(); string tag = bis.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var text = l.Art switch { Zustandsart.Herzinfarkt => TextRef.Von("karriere_leute.krank_herz", ("bis", tag)), Zustandsart.Schlaganfall => TextRef.Von("karriere_leute.krank_schlag", ("bis", tag)), _ => TextRef.Von("karriere_leute.krank", ("was", "@" + Koerpertexte.Schluessel(l.Art)), ("bis", tag)) };
        K.Beziehungen.Notiere(0, text); if (l.Stufe >= Stufe.Schwer) K.Halte(Anhaltegrund.UnfallBeiFreunden, 0, text);
        FragtNachKrankenhaus(g);
    }

    /// <summary>Wer ins Krankenhaus gehört, wählt selbst, ob er geht (P121). Gefragt wird, solange es noch etwas ändert. ANNAHME: drei Tage Zeit zum Antworten, ohne Antwort geht er.</summary>
    private void FragtNachKrankenhaus(Gesundheit g)
    {
        foreach (var l in g.Leiden.ToArray())
        {
            int tage = Koerperlich.Krankenhaus(l.Stufe);
            if (l.OhneKrankenhaus || tage <= 0 || Tag - l.Ab >= tage || l.Art is Zustandsart.Herzinfarkt or Zustandsart.Schlaganfall || K.Fragen.Offen.Any(f => f.Art == "leute/krankenhaus" && f.Zahl == (int)l.Art)) continue;
            var koerper = KoerperFuerTour(K.Spieler); double mit = Koerperlich.DauerschadenChance(koerper, AlsLeiden(l), K.Heute), ohne = Koerperlich.DauerschadenChance(koerper, AlsLeiden(l with { OhneKrankenhaus = true }), K.Heute);
            if (ohne <= mit) continue;
            static string P(double x) => ((int)Math.Round(100 * x)).ToString(System.Globalization.CultureInfo.InvariantCulture);
            K.Fragen.Stelle("leute/krankenhaus", TextRef.Von("karriere_leute.frage_krankenhaus", ("was", "@" + Koerpertexte.Schluessel(l.Art))),
                new[] { TextRef.Von("karriere_leute.antwort_krankenhaus", ("tage", tage - (Tag - l.Ab)), ("prozent", P(mit))), TextRef.Von("karriere_leute.antwort_daheim", ("prozent", P(ohne))) }, 0, 0, K.Heute.AddDays(3), 0, (int)l.Art);
        }
    }

    private void MerkeFrage(Fahrt f) { if (K.Spieler == 0 || !K.SpielerLebt || !f.Leute.Contains(K.Spieler)) return; if (f.Abreise.AddDays(-1) > K.Heute) Merke(f.Abreise.AddDays(-1), "leute/verletzt_los", 0, f.Nr); else FragtObVerletztLos(f.Nr); /* geht es schon morgen los, fragt es gleich (WM-NACHFIX N6) */ }
    /// <summary>Am Tag davor. Ohne Antwort geht er, denn geplant hat er es selbst und die Verletzung stand dabei.</summary>
    private void FragtObVerletztLos(int nr)
    {
        if (!K.SpielerLebt || K.Fahrten.Finde(nr) is not { Stand: Fahrtstand.Geplant } f || !f.Leute.Contains(K.Spieler) || f.Abreise.DayNumber - Tag != 1 || KrankBis(K.Spieler) is not { } bis || bis <= f.Abreise || !KannKlettern(K.Spieler) || K.Fragen.Offen.Any(q => q.Art == "leute/verletzt_los" && q.Zahl == nr)) return;
        K.Fragen.Stelle("leute/verletzt_los", TextRef.Von("karriere_leute.frage_verletzt_los", ("ziel", K.Regeln.Berge[f.Ziel].Name), ("bis", bis.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture))), new[] { TextRef.Von("karriere_leute.antwort_trotzdem_los"), TextRef.Von("karriere_leute.antwort_bleibt_hier") }, 0, 0, f.Abreise, 0, nr);
    }

    private void BleibtDaheim(Zustandsart art)
    {
        if (_krank.Finde(K.Spieler) is not { } g) return; int i = g.Leiden.FindIndex(l => l.Art == art);
        if (i < 0) return; g.Leiden[i] = g.Leiden[i] with { OhneKrankenhaus = true };
        K.Beziehungen.Notiere(0, TextRef.Von("karriere_leute.bleibt_daheim")); K.Zeit.VerlasstKrankenhaus(K.Spieler);
    }

    private Gesundheit Krank(int wer) { if (_krank.Finde(wer) is { } g) return g; return _krank[wer] = new Gesundheit(); }
    private void Raeume(int wer) { if (_krank.Finde(wer) is { } g && g.Trauer > 0 && Trauer(wer) <= 0) g.Trauer = 0; if (_krank.Finde(wer) is { } h && h.Leer(Tag)) _krank.Entferne(wer); }

    public DateOnly? KrankBis(int wer) => _krank.Finde(wer) is { } g && g.KrankBis > Tag ? DateOnly.FromDayNumber(g.KrankBis) : null;
    public IReadOnlyList<Dauerschaden> Dauerschaeden(int wer) => (_krank.Finde(wer)?.Dauer ?? Enumerable.Empty<Dauerschaden>()).Concat(Wer(wer).Verschleiss).ToArray();
    public bool HatteSchlaganfall(int wer) => _krank.Finde(wer)?.Schlaganfall ?? false;

    /// <summary>Losgehen darf man jederzeit, wenn man es riskieren will (P121). Nur aus dem Krankenhaus kommt man nicht heraus. Das gilt für den Spieler, die anderen warten.</summary>
    private bool DarfTrotzdem(int wer) => DarfTrotzdem(wer, Tag);
    private bool DarfTrotzdem(int wer, int tag) => _krank.Finde(wer) is { } g && g.Leiden.All(l => l.OhneKrankenhaus || tag - l.Ab >= Koerperlich.Krankenhaus(l.Stufe)) && !KoerperFuerTour(wer).KaumAnsprechbar && KoerperFuerTour(wer).Gehen.Kann == Kann.Selbst;

    // ---- Verletzt ----------------------------------------------------------------------------------------------------------------------------------------

    public void Verletze(int wer, DateOnly bis, int schwere)
    {
        if (!K.Bestand.Lebt(wer) || bis <= K.Heute || KrankBis(wer) >= bis) return;
        HoleNach(wer);
        Rostet(wer);
        Krank(wer).KrankBis = bis.DayNumber;
        Merke(bis, "leute/gesund", wer);
        Melde(new Verletzt(wer, bis, schwere));
        if (wer != K.Spieler && K.SpielerLebt && K.Beziehungen.Kennt(K.Spieler, wer)) K.Halte(Anhaltegrund.UnfallBeiFreunden, wer);
    }

    private void WiederGesund(int wer, Gesundheit g)
    {
        g.KrankBis = 0;
        if (_person.Finde(wer) is { } p) p.Gerechnet = Tag;
        StelleForm(wer);
        Raeume(wer);
        Melde(new Genesen(wer));
        if (wer == K.Spieler) K.Halte(Anhaltegrund.VerletzungVerheilt, wer);
    }

    public void Erkrankt(int wer, Zustandsart art, Stufe stufe)
    {
        if (!K.Bestand.Lebt(wer) || stufe == Stufe.Keine) return;
        int tage = (int)Math.Ceiling(Koerperlich.Heildauer(art, stufe));
        VomBergVerletzt(wer, art, stufe, tage);
        if (stufe >= Stufe.Mittel) Verletze(wer, K.Heute.AddDays(tage), (int)stufe);
    }

    /// <summary>Eine Verletzung, die noch so viele Tage heilt. Hatte er sie schon und ist sie nicht schlimmer geworden, bleibt es bei der alten.</summary>
    private void VomBergVerletzt(int wer, Zustandsart art, Stufe stufe, int tage)
    {
        if (!K.Bestand.Lebt(wer) || tage <= 0 || stufe == Stufe.Keine) return;
        var g = Krank(wer); K.Kern.Anlage.Verschleiss.MerkeVerletzung(Wer(wer), art, stufe);
        int i = g.Leiden.FindIndex(l => l.Art == art);
        if (i >= 0 && g.Leiden[i].Stufe >= stufe && g.Leiden[i].Bis >= Tag + tage) return;
        if (i >= 0) g.Leiden.RemoveAt(i);
        if (art == Zustandsart.Schlaganfall) g.Schlaganfall = true;
        if (art == Zustandsart.Herzinfarkt) g.Infarkt = true;
        double ganz = Koerperlich.Heildauer(art, stufe);
        g.Leiden.Add(new(art, stufe, Tag, tage, Math.Round(Math.Min(1, tage / ganz), 4)));
        Merke(K.Heute.AddDays(tage), "leute/heilt", wer, (int)art);
    }

    /// <summary>Die Heilung ist zu Ende. Einmal wird gewürfelt, ob etwas bleibt (P121).</summary>
    private void Geheilt(int wer, Zustandsart art)
    {
        if (_krank.Finde(wer) is not { } g || g.Leiden.Find(l => l.Art == art && l.Bis == Tag) is not { } l) return;
        double p = Koerperlich.DauerschadenChance(KoerperFuerTour(wer), AlsLeiden(l), K.Heute);
        g.Leiden.Remove(l);
        if (p > 0 && Wuerfel.Random() < p)
        {
            var bleibt = art switch { Zustandsart.Herzinfarkt => new Dauerschaden(art, l.Stufe), Zustandsart.Schlaganfall => new(Zustandsart.Gehirnerschuetterung, Stufe.Mittel), _ => new(art, Koerperlich.WasBleibt(art, l.Stufe)) };
            if (art == Zustandsart.Herzinfarkt) g.Herzschaden = true; else g.Dauer.Add(bleibt);
            Melde(new SchadenGeblieben(wer, bleibt.Art, bleibt.Stufe)); if (wer == K.Spieler && K.SpielerLebt) K.Beziehungen.Notiere(0, TextRef.Von("karriere_leute.bleibt_zurueck", ("was", "@" + Koerpertexte.Schluessel(bleibt.Art))));
        }
        Raeume(wer);
    }

    /// <summary>ANNAHME: Zuhause geht jeder so lange ins Krankenhaus, wie es nötig ist. Nur der Spieler kann sich anders entscheiden.</summary>
    private Leiden AlsLeiden(Heilung l) => new()
    {
        Art = l.Art, Stufe = l.Stufe, Rest = l.Noch(Tag), Heiltage = l.Rest > 0 ? l.Tage / l.Rest : l.Tage, Tage = Tag - l.Ab, Geschient = true, Verbunden = true, Geprueft = true,
        Krankenhaustage = l.OhneKrankenhaus ? 0 : Koerperlich.Krankenhaus(l.Stufe),
    };

    // ---- Der Körper für eine Tour (P62, P121) ---------------------------------------------------------------------------------------------------------------------

    public Koerper KoerperFuerTour(int wer)
    {
        var k = new Koerper(Wer(wer), Koerperlich);
        k.Alt = k.Wer.Alter(K.Heute) is var a and > 32 ? a : 0;     // dieselbe Grenze wie im Körper, darunter lässt nichts nach
        if (_krank.Finde(wer) is { } g)
        {
            foreach (var l in g.Leiden) if (l.Noch(Tag) > 0) k._leiden.Add(AlsLeiden(l));
            k._dauer.AddRange(g.Dauer);
            (k.HatteSchlaganfall, k.Herzschaden, k.Verfassung) = (g.Schlaganfall, g.Herzschaden, Verfassung(wer));
            k.Energie = Math.Min(k.Energie, k.Obergrenze = Obergrenze(wer, g));
        }
        double[] form = new double[4]; bool fehlt = false;
        for (int i = 0; i < 4; i++) fehlt |= (form[i] = FehltForm(wer, (Faehigkeit)i)) > 0;
        if (fehlt) k.FormFehlt = form;
        return k;
    }

    public Koerper? KoerperAmBerg(int wer) => _krank.Finde(wer) is null && Wer(wer).Alter(K.Heute) <= 32 && Enumerable.Range(0, 4).All(i => FehltForm(wer, (Faehigkeit)i) <= 0) ? null : KoerperFuerTour(wer);

    public double Koennen(int wer, Faehigkeit f)
    {
        var k = Wer(wer);
        // Wer jung und gesund ist, bei dem zählt nur die Form
        if (_krank.Finde(wer) is null && k.Alter(K.Heute) <= 32) return Math.Max(0, k[f] - FehltForm(wer, f));
        return KoerperFuerTour(wer).Koennen(f);
    }
    public double Koennen(int wer, Faehigkeit f, double schwer)
    {
        var k = Wer(wer); if (_krank.Finde(wer) is null && k.Alter(K.Heute) <= 32) return Math.Max(0, k[f] - FehltForm(wer, f)); return KoerperFuerTour(wer).Koennen(f, schwer);
    }
    public double MitAlter(int wer, Faehigkeit f) => Koerperlich.MitAlter(Wer(wer), f, K.Heute);

    public void VomBerg(int wer, Koerper koerper, string ziel = "", double trauer = 0)
    {
        if (!K.Bestand.Lebt(wer)) return;
        if (koerper.Tot) { Stirbt(wer, Todesart.AmBerg, ziel, koerper.Ursache); return; }
        var g = Krank(wer);
        int bis = 0; var schlimmste = Stufe.Leicht;
        // Was am Berg ausgeheilt ist, ist weg, was noch da ist, heilt zuhause weiter
        g.Leiden.RemoveAll(l => koerper.Leiden.All(x => x.Art != l.Art));
        foreach (var x in koerper.Leiden)
        {
            int tage = (int)Math.Ceiling(x.Heiltage * x.Rest);
            if (tage <= 0) continue;
            g.Leiden.RemoveAll(l => l.Art == x.Art);
            VomBergVerletzt(wer, x.Art, x.Stufe, tage);
            if (x.Stufe >= Stufe.Mittel) { bis = Math.Max(bis, tage); if (x.Stufe > schlimmste) schlimmste = x.Stufe; }
        }
        foreach (var d in koerper.Dauerschaeden) if (!g.Dauer.Contains(d)) { g.Dauer.Add(d); Melde(new SchadenGeblieben(wer, d.Art, d.Stufe)); }
        (g.Schlaganfall, g.Herzschaden) = (g.Schlaganfall || koerper.HatteSchlaganfall, g.Herzschaden || koerper.Herzschaden);
        (g.Kopf, g.KopfAm) = (Math.Round(koerper.Verfassung, 3), Tag);
        (g.Zehrt, g.ZehrtAm) = (Math.Round(koerper.Obergrenze, 2), Tag);
        if (trauer > g.Trauer) (g.Trauer, g.TrauerAm) = (Math.Round(Math.Min(R.TrauerHoechstens, trauer), 3), Tag);
        if (bis > 0) Verletze(wer, K.Heute.AddDays(bis), (int)schlimmste);
        Raeume(wer);
    }

    // ---- Älter werden (WM1.4: P65, P299) ---------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Einmal im Jahr am Geburtstag wird gewürfelt, ob im nächsten Lebensjahr etwas mit dem Herzen kommt oder ob es sein letztes ist (P343).</summary>
    private void Altere(int wer, int alter)
    {
        if (alter < 40) return;
        var g = _krank.Finde(wer); var k = KoerperFuerTour(wer);
        double infarkt = Koerperlich.InfarktJeTag(k, K.Heute) * 365, schlag = Koerperlich.SchlaganfallJeTag(k, K.Heute, 0) * 365;
        if (Wuerfel.Random() < infarkt) Merke(ImJahr(), "leute/herz", wer, (int)Zustandsart.Herzinfarkt);
        if (Wuerfel.Random() < schlag) Merke(ImJahr(), "leute/herz", wer, (int)Zustandsart.Schlaganfall);
        if (Wuerfel.Random() < R.Sterbechance(alter, k.Wer.Frau, g?.Infarkt ?? false, g?.Schlaganfall ?? false, (g?.Dauer.Count ?? 0) + k.Wer.Verschleiss.Count + (g?.Herzschaden == true ? 1 : 0))) Merke(ImJahr(), "leute/tod", wer);
    }
    // ---- Verschleiß (Auftrag ALTER) --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Sein Leben lang derselbe Wurf, je Lebensjahr eine Stelle. So steht nichts davon im Spielstand, und nach dem Laden kommt dasselbe.</summary>
    private FesterWurf Verschleisswurf(int wer) => new($"{K.Saat}|verschleiss|{wer}");
    /// <summary>Wer mit über 50 in die Welt kommt, hat schon ein Leben hinter sich.</summary>
    private void VerschleissVonFrueher(Kletterer k) { if (k.Alter(K.Heute) is var a && a > K.Kern.Anlage.Verschleiss.Ab && k.Verschleisswurf is null && k.Verschleiss.Count == 0) K.Kern.Anlage.Verschleiss.BisHeute(k, a, Verschleisswurf(k.Nummer)); }
    /// <summary>Einmal im Jahr am Geburtstag. Trifft es ihn, kommt es an irgendeinem Tag in diesem Lebensjahr.</summary>
    private void Verschleisst(int wer, int alter) { var v = K.Kern.Anlage.Verschleiss; if (alter < v.Ab || Verschleisswurf(wer) is var w && !v.Trifft(Wer(wer), alter, w[alter])) return; Merke(K.Heute.AddDays((int)(w[alter + 1000] * 364)), "leute/verschleiss", wer, alter); }
    private void VerschleissKommt(int wer, int alter)
    {
        if (!K.Bestand.Lebt(wer) || K.Kern.Anlage.Verschleiss.EinJahr(Wer(wer), alter, Verschleisswurf(wer)[alter]) is not { } d) return;
        Melde(new SchadenGeblieben(wer, d.Art, d.Stufe)); if (wer != K.Spieler) return; string wo = "karriere_leute.verschleiss_" + d.Art.ToString().ToLowerInvariant(); K.Beziehungen.Notiere(0, TextRef.Von(d.Stufe == Stufe.Leicht ? wo : wo + "_mehr"));
    }
    private DateOnly ImJahr() => K.Heute.AddDays((int)Wuerfel.RandRange(364));

    private void StirbtImAlter(int wer)
    {
        // Am Berg gibt es diesen Tod nicht, dort gelten die normalen Regeln. Dann trifft es ihn zuhause
        if (K.Fahrten.Laufende(wer) is { } f) { Merke((f.Rueckkehr > K.Heute ? f.Rueckkehr : K.Heute).AddDays(7), "leute/tod", wer); return; }
        Stirbt(wer, Todesart.Alter);
    }

    /// <summary>Ein Notfall, an dem niemand sofort stirbt: zehn Tage Krankenhaus und ein halbes Jahr Pause.</summary>
    private void HerzOderSchlaganfall(int wer, Zustandsart art) => HerzOderSchlaganfall(wer, art, false);
    private void HerzOderSchlaganfall(int wer, Zustandsart art, bool amBerg)
    {
        if (!amBerg && K.Fahrten.Lage(wer) == Lebenslage.Berg) return;      // am Berg würfelt das der Körper
        Melde(new HerzOderSchlag(wer, art));
        Erkrankt(wer, art, Stufe.SehrSchwer);
    }

    // ---- Verfassung und Trauer (P54) ---------------------------------------------------------------------------------------------------------------------------------------------

    public double Trauer(int wer)
    {
        if (_krank.Finde(wer) is not { Trauer: > 0 } g) return 0;
        var k = Wer(wer);
        double imMonat = Hat(k, "RESERVED") ? R.TrauerVerschlossen : Hat(k, "AMBITIOUS") || Hat(k, "ADVENTUROUS") ? R.TrauerEhrgeizig : R.TrauerMonat;
        return Math.Max(0, g.Trauer - (Tag - g.TrauerAm) * imMonat * 12 / 365.25);
    }

    /// <summary>Zuhause erholt sich der Kopf jeden Tag ein Stück, aber nie über das hinaus, was die Trauer zulässt.</summary>
    public double Verfassung(int wer) => _krank.Finde(wer) is not { } g ? 100 : Math.Min(100 - Trauer(wer), Kopf(wer, g));

    public void UrlaubZuZweit(int wer)
    {
        if (_krank.Finde(wer) is not { Trauer: > 0 } g || !Hat(Wer(wer), "SOCIABLE")) return; (g.Trauer, g.TrauerAm) = (Math.Max(0, Math.Round(Trauer(wer) - (R.TrauerGesellig - R.TrauerMonat), 3)), Tag); Raeume(wer);
    }

    private bool GrossesProjekt(int wer, Fahrt f) => K.Planung.Lebenstraum(wer)?.Berg == f.Ziel || K.Planung.Ziele(wer) is { Count: > 0 } z && z[0].Berg == f.Ziel;

    /// <summary>Ehrgeizigen und Abenteuerlustigen hilft die nächste Tour, Geselligen eine mit Freunden.</summary>
    private void TrauerNachTour(int wer, Fahrt f)
    {
        if (_krank.Finde(wer) is not { Trauer: > 0 } g) return;
        var k = Wer(wer); double t = Trauer(wer);
        // ANNAHME: Ein großes Projekt ist der Lebenstraum oder das oberste Ziel. Gesellige brauchen einen Freund dabei (WM-FUNDE K C26)
        if (Hat(k, "AMBITIOUS") || Hat(k, "ADVENTUROUS")) t -= g.Projekt == f.Nr || GrossesProjekt(wer, f) ? R.TrauerNachProjekt : R.TrauerNachTour; else if (Hat(k, "SOCIABLE") && K.Beziehungen.Freunde(wer).Intersect(f.Leute).Any()) t -= R.TrauerGesellig - R.TrauerMonat;
        (g.Trauer, g.TrauerAm) = (Math.Max(0, Math.Round(t, 3)), Tag);
        Raeume(wer);
    }

    /// <summary>Wer ihn mochte, trauert. Wer dabei war, den trifft es härter.</summary>
    private void Trauern(Gestorben m)
    {
        var dabei = K.Fahrten.Laufende(m.Wer)?.Leute ?? Array.Empty<int>();
        foreach (int w in K.Beziehungen.Bekannte(m.Wer).Union(dabei).Order())
        {
            if (w == m.Wer || !K.Bestand.Lebt(w)) continue;
            bool da = dabei.Contains(w); double s = K.Beziehungen.Sympathie(w, m.Wer);
            if (!da && s < R.TrauertAb) continue;
            var k = Wer(w); var naehe = s >= R.EngAb ? Naehe.Eng : s >= R.TrauertAb ? Naehe.Freund : Naehe.Team;
            double v = K.Kern.Gemuetsregeln.Verlust(da ? Erlebnis.TodDaneben : Erlebnis.TodGehoert, Wesenszuege.Von(k, K.Kern.Eigenschaften), k[Faehigkeit.Nerven], 100, 0, naehe, 0, PartnerAmAnfang(w) == m.Wer);
            if (v <= 0) continue;
            double trauer = Trauer(w); var g = Krank(w); double kopf = Verfassung(w);
            (g.Trauer, g.TrauerAm) = (Math.Round(Math.Min(R.TrauerHoechstens, trauer + v), 3), Tag);
            (g.Kopf, g.KopfAm) = (Math.Round(Math.Clamp(kopf - v, 0, 100), 3), Tag);
        }
    }
}
