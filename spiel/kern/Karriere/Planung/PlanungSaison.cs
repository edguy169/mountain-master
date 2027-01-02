using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere.Zeit;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Planung;

// Saison und Jahre planen (WM3.2: P85, P217, P218, P228, P241, P268, P288, P343)
public sealed partial class Planungsthema
{
    private static Fahrtart Art(Bergblick b) => b.Abenteuer ? Fahrtart.Abenteuer : b.Expedition ? Fahrtart.Expedition : Fahrtart.Tour;

    private void VerbindeSaison()
    {
        // Wer hört, dass ein anderer dasselbe vorhat, schaut, ob er schneller sein kann (P238)
        Auf<PlanVerraten>(m => { if (_kopf.TryGetValue(m.An, out var k) && !SelbstDran(m.An) && (k.Traum?.Berg == m.Ziel || k.Kleine.Any(z => z.Berg == m.Ziel)) && !k.Plaene.Any(p => p.Ziel == m.Ziel)) PlaneNeu(m.An); });
        // Ist die letzte geplante Tour vorbei oder geplatzt, wird neu geplant (P217)
        Auf<FahrtVorbei>(m => { _fahrten.Remove(m.Fahrt.Nr); foreach (int w in m.Fahrt.Leute) Fertig(w, m.Fahrt.Nr); });
        Auf<VomBergZurueck>(m => ZiehtWeiter(m.Fahrt, m.Ergebnis));
        Auf<FahrtVerschoben>(m => IstVerschoben(m.Fahrt)); Auf<FahrtGeplant>(m => { NenntRoute(m.Fahrt); Teilnehmer(m.Fahrt); MerkeRechnen(m.Fahrt); }); Auf<NichtDabei>(m => Fertig(m.Wer, m.Fahrt.Nr));
        Auf<FahrtGeplatzt>(m => { var n = _fahrten.GetValueOrDefault(m.Fahrt.Nr); _fahrten.Remove(m.Fahrt.Nr); foreach (int w in m.Fahrt.Leute) Fertig(w, m.Fahrt.Nr); if (m.Grund != Platzgrund.KeinPlan && n is { Art: Vorhabenart.Projekt or Vorhabenart.Traum, Verschoben: 0 } && K.Bestand.Lebt(m.Fahrt.Leiter)) NaechstesJahr(m.Fahrt, n); });
        Auf<Genesen>(m => PlaneNeu(m.Wer)); Auf<Umgezogen>(m => PlaneNeu(m.Wer));
    }

    private void Fertig(int wer, int fahrt) { if (!K.Bestand.Lebt(wer) || !_kopf.TryGetValue(wer, out var k)) return; k.Plaene.RemoveAll(p => p.Fahrt == fahrt); if (k.Plaene.Count == 0) { if (SelbstDran(wer)) { if (K.Fahrten.Von(wer).Count == 0) SchlagVor(wer); } else DenktNach(wer, 3 + (int)Wuerfel.RandRange(18)); } }
    /// <summary>Wer eine Fahrt plant, weiß, wo er hinaufwill (P219, P252). Steht noch keine Route fest, nimmt der Leiter die, die ihm am besten gefällt. Beim Spieler bleibt sie offen, bis er eine aussucht.</summary>
    private void NenntRoute(Fahrt f) { if (f.Route.Length > 0 || f.Art is Fahrtart.Klettergarten or Fahrtart.Abenteuer || SelbstDran(f.Leiter) || R.Finde(f.Ziel) is null || !_kopf.ContainsKey(f.Leiter)) return; string r = Routen(f.Leiter, f.Ziel).FirstOrDefault() ?? LeichtesteRoute(f.Ziel)?.Route.Id ?? Routen(f.Ziel).OrderBy(x => x.Stufe).FirstOrDefault()?.Route.Id ?? ""; if (r.Length > 0) K.Fahrten.SetzeZiel(f, f.Ziel, r); }
    private void Streiche(Denkstand k, Planstand p) { K.Vormerkliste.Streiche(p.Vormerkung); k.Plaene.Remove(p); }
    /// <summary>Eine geplante Fahrt steht bei jedem im Kalender, der mitfährt.</summary>
    private void Teilnehmer(Fahrt f) { foreach (int w in f.Leute) if (_kopf.TryGetValue(w, out var k) && !k.Plaene.Any(p => p.Fahrt == f.Nr)) k.Plaene.Add(new Planstand { Nr = _planNr++, Art = _fahrten.GetValueOrDefault(f.Nr)?.Art ?? (f.Art == Fahrtart.Expedition ? Vorhabenart.Projekt : Vorhabenart.Tour), Ziel = f.Ziel, Route = f.Route, Ab = Tag(f.Abreise), Tage = Tag(f.BergBis) - Tag(f.BergAb) + 1, Fahrt = f.Nr, Kosten = Braucht(w, f.Ziel, f.Art, f.Leute.Count, f.Abreise, Tag(f.BergBis) - Tag(f.BergAb) + 1) }); }
    /// <summary>An diesem Tag fragt der Leiter nach, ob bei allen das Geld da ist. Verschiebt sich die Fahrt, verschiebt sich das mit, und der alte Tag gilt nicht mehr.</summary>
    private int PruefTag(Fahrt f) => Tag(f.Abreise) - (f.Art == Fahrtart.Expedition ? R.FristExpedition : R.FristTour) - R.PruefenVorFrist;
    private void MerkePruefung(Fahrt f) { if ((f.Art == Fahrtart.Tour || f.Art == Fahrtart.Expedition) && PruefTag(f) is var tag && tag > HeuteNr) Merke(Datum(tag), "planung/frist", 0, f.Nr); }
    /// <summary>Am Tag davor rechnet der Leiter aus, wie lange sie brauchen. Das gilt für jede Expedition, auch für die der Vereine und Staaten.</summary>
    private int RechenTag(Fahrt f) => Math.Max(HeuteNr, PruefTag(f) - 1);
    private void MerkeRechnen(Fahrt f) { if (f.Art == Fahrtart.Expedition && f.Stand == Fahrtstand.Geplant && Tag(f.Abreise) > HeuteNr + 1) Merke(Datum(Math.Max(HeuteNr + 1, RechenTag(f))), "planung/rechnen", 0, f.Nr); }
    private void IstVerschoben(Fahrt f) { MerkePruefung(f); MerkeRechnen(f); foreach (int w in f.Leute) if (_kopf.TryGetValue(w, out var k)) foreach (var p in k.Plaene) if (p.Fahrt == f.Nr) p.Ab = Tag(f.Abreise); }
    private void Notiere(Fahrt f, long plan, Vorhabenart art, int verschoben = 0) { _fahrten[f.Nr] = new Fahrtnotiz(plan, art, verschoben); MerkePruefung(f); if (K.Expeditionen.Genehmigung(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count).Stand != Genehmigungsstand.Unnoetig) K.Expeditionen.Beantrage(f.Nr); }

    public IReadOnlyList<Vorhaben> Jahresplan(int wer) => _kopf.GetValueOrDefault(wer)?.Plaene.OrderBy(p => p.Ab).ThenBy(p => p.Nr).Select(p => K.Fahrten.Finde(p.Fahrt) is { } f ? new Vorhaben(p.Art, f.Ziel, f.Route, f.Abreise, Tag(f.BergBis) - Tag(f.BergAb) + 1, f.Nr) : new Vorhaben(p.Art, p.Ziel, p.Route, Datum(p.Ab), p.Tage, 0)).ToArray() ?? Array.Empty<Vorhaben>();

    // ---- Nachdenken (P217, P343) ----------------------------------------------------------------------------------------------------------------

    private void Nachdenken(int wer)
    {
        if (!_kopf.TryGetValue(wer, out var k) || SelbstDran(wer)) return; k.Naechste = 0; DenktNach(wer, R.NeuNachdenken); if (!Klettert(wer) || !K.Ruhm.PlantNochNeues(wer) || K.Bestand.Alter(wer) < 18) return;
        // Verletzt oder krank: auskurieren, danach wird neu geplant
        if (K.Leute.KrankBis(wer) is { } krank) { DenktNach(wer, Math.Clamp(Tag(krank) - HeuteNr + 1, 1, R.NeuNachdenken)); return; } if (K.Fahrten.Laufende(wer) is not null) return; if (K.Beziehungen.Babypause(wer) is { } pause && pause > K.Heute) { DenktNach(wer, Math.Clamp(Tag(pause) - HeuteNr, 1, R.NeuNachdenken)); return; }
        var w = Wesen(wer); var kraft = Kraefte(wer); if (k.Traum is null && !k.Aufgegeben) NeuerTraum(wer, k); ErneuereKleine(wer, k, w); SucheLinien(wer, k, w, kraft);
        // Im Staatskader setzt der Staat die großen Touren an, selbst geht man nur an die Hausberge (P83, P187)
        if (K.Expeditionen.StaatPlant(wer)) { PlaneWochenenden(wer, k); return; } PlaneGrosses(wer, k, w); PlaneTouren(wer, k, w, kraft); PlaneWochenenden(wer, k);
    }

    // ---- Kalender, freie Zeit, Familie, Geld (P217, P218) --------------------------------------------------------------------------------------------

    private bool Kalenderfrei(int wer, Denkstand k, DateOnly von, DateOnly bis, long ausser) => K.Fahrten.Frei(wer, von, bis) && !k.Plaene.Any(p => p.Fahrt == 0 && p.Nr != ausser && p.Art != Vorhabenart.Wochenende && p.Ab < Tag(bis) && Tag(von) < p.Ab + p.Tage + 6);

    /// <summary>
    /// Kann er so lange weg? Fürs Hobby reicht der Urlaub, wem es sehr wichtig ist, der fehlt für ein großes Ziel auch unbezahlt, und wer fürs Klettern lebt, so oft es geht (P267). Die Familie redet mit (P255).
    /// </summary>
    private bool DarfFehlen(int wer, DateOnly von, DateOnly bis, Zielgewicht z)
    {
        var u = K.Geld.Urlaub(wer, von, bis); var b = Bedeutung(wer); if (!u.Geht && b != Karriere.Bedeutung.Lebensinhalt) return false; if (u.VerlorenerLohn > 0 && b == Karriere.Bedeutung.Hobby && z < Zielgewicht.Traum || u.VerlorenerLohn > 0 && b == Karriere.Bedeutung.SehrWichtig && z < Zielgewicht.Gross) return false;
        return K.Beziehungen.WasSagtDieFamilie(wer, "", von, bis) switch { Familienantwort.Streit => z == Zielgewicht.Traum || b == Karriere.Bedeutung.Lebensinhalt, Familienantwort.Ungern => z >= Zielgewicht.Gross || b != Karriere.Bedeutung.Hobby, _ => true };
    }

    private bool ImKader(int wer) => Startregeln.Staatskader(Wer(wer).Land, K.Heute.Year);
    /// <summary>Was diese Fahrt ihn kostet: sein Teil der Kasse, die Reise, was an Ausrüstung fehlt und der Lohn, der ihm entgeht (P218).</summary>
    private int Braucht(int wer, string ziel, Fahrtart art, int leute, DateOnly ab, int tage, Reiseweg? weg = null, Aufstellung? plan = null, int zahlt = -1, string route = "")
    {
        if (ImKader(wer) || art == Fahrtart.Klettergarten) return 0; var r = weg ?? K.Zeit.Reise(wer, ziel, ab); return (zahlt >= 0 ? zahlt : (int)Math.Ceiling(K.Geld.Kosten(wer, ziel, art, leute, ab, tage, plan).Summe / (double)Math.Max(1, leute))) + (zahlt == 0 ? 0 : r.Kosten) + K.Geld.FehlendeAusruestung(wer, ziel, art, route) + K.Geld.Urlaub(wer, ab, ab.AddDays(r.TageHin + tage + r.TageZurueck - 1)).VerlorenerLohn;
    }
    public Tourkosten WasKostetEs(int wer, Fahrt f)
    {
        if (ImKader(wer) || f.Art == Fahrtart.Klettergarten) return new(0, 0, 0, 0); if (K.Expeditionen.Firmenfahrt(f.Nr)) return new(0, 0, 0, K.Geld.LohnFuer(f.Nr, wer)); int kasse = K.Geld.GeldFuer(f.Nr)?.Teile.GetValueOrDefault(wer) ?? 0;
        return new(kasse, K.Geld.WerZahltReise(f.Nr, wer) == Reisezahler.Selbst ? K.Zeit.Reisekosten(f, wer) : 0, K.Geld.FehlendeAusruestung(wer, f.Ziel, f.Art, f.Route), K.Geld.LohnFuer(f.Nr, wer));
    }
    public int Zurueckgelegt(int wer) => Zurueckgelegt(wer, 0);
    /// <summary>Was er für anderes braucht, das vorher bezahlt werden muss. Ist der Stichtag vorbei, ist es schon vom Konto weg.</summary>
    private int Zurueckgelegt(int wer, long ausser) { int m = 0; if (_kopf.TryGetValue(wer, out var k)) foreach (var p in k.Plaene) if (p.Nr != ausser && (p.Fahrt == 0 || p.Ab - (R.Finde(p.Ziel) is { } z && (z.Expedition || z.Abenteuer) ? R.FristExpedition : R.FristTour) >= HeuteNr)) m += p.Kosten; return m; }

    /// <summary>Was er bis zum Stichtag aufbringt: Erspartes, was bis dahin dazukommt, und für ein großes Ziel der Kredit, den er sich traut (P220).</summary>
    private int Aufbringen(int wer, Fahrtart art, DateOnly ab, bool traum, long ausser = 0)
    {
        double monate = Math.Max(0, Tag(ab) - (art is Fahrtart.Expedition or Fahrtart.Abenteuer ? R.FristExpedition : R.FristTour) - HeuteNr) / 30.4; int mehr = K.Geld.Ueberschuss(wer); double da = Eigenes(wer, art, traum) + mehr * monate * (mehr > 0 ? R.SparenMal : 1) - Zurueckgelegt(wer, ausser); if ((art == Fahrtart.Expedition || traum) && K.Beziehungen.GeldGrenze(wer, traum) >= (int)Geldstufe.Kredit) da += K.Geld.TrautSichKredit(wer, traum); return (int)da;
    }
    /// <summary>Bei gemeinsamem Geld redet der Partner mit (P259): Für eine Expedition gibt es dann vielleicht nur die Hälfte vom Ersparten oder gar nichts.</summary>
    private double Eigenes(int wer, Fahrtart art, bool traum) { double konto = K.Geld.Konto(wer); if (konto <= 0 || art != Fahrtart.Expedition && !traum) return konto; int bis = K.Beziehungen.GeldGrenze(wer, traum); return bis >= (int)Geldstufe.GanzesErspartes ? konto : bis >= (int)Geldstufe.HalbesErspartes ? konto / 2 : 0; }
    /// <summary>Der Spieler entscheidet selbst, was er nimmt, aber der Partner merkt es (P259).</summary>
    private void MerktDerPartner(int wer, Fahrt f, int kosten) { if (f.Art != Fahrtart.Expedition || !K.Beziehungen.HatPartner(wer) || kosten <= 0) return; int konto = K.Geld.Konto(wer); var stufe = kosten <= konto / 2 ? Geldstufe.HalbesErspartes : kosten <= konto ? Geldstufe.GanzesErspartes : Geldstufe.Kredit; bool traum = Lebenstraum(wer)?.Berg == f.Ziel; if (wer == K.Spieler) K.Beziehungen.WillGemeinsamesGeld(f.Nr, kosten, stufe, traum); else K.Beziehungen.NimmtGemeinsamesGeld(wer, stufe, traum); }

    /// <summary>
    /// Reicht das Geld? Gefragt wird vorher, für alles zusammen, was er schon vorhat. Auf Stiftung und Verlag baut nur, wer das meiste selbst hat und dessen Antrag noch rechtzeitig dran ist.
    /// </summary>
    private (bool Ja, int Braucht, int Da) Geld(int wer, string ziel, Fahrtart art, int leute, DateOnly ab, int tage, bool traum, long ausser = 0, Reiseweg? weg = null, Aufstellung? plan = null, int zahlt = -1, string route = "")
    {
        if (ImKader(wer)) return (true, 0, 0); int braucht = Braucht(wer, ziel, art, leute, ab, tage, weg, plan, zahlt, route), da = Aufbringen(wer, art, ab, traum, ausser); /* reicht es nicht, verzichten sie lieber auf den Nachschub */ if (art == Fahrtart.Abenteuer && da < braucht * R.GeldLuft && !SelbstDran(wer) && zahlt < 0 && K.Geld.NachschubVerzichtbar(ziel, ab, leute) is > 0 and var spart) braucht = Math.Min(braucht, Braucht(wer, ziel, art, leute, ab, tage + K.Kern.Abenteuerplan(ziel, ab.Year, leute, true).Tage - K.Kern.Abenteuerplan(ziel, ab.Year, leute).Tage, weg, plan) - spart); if (da >= braucht * R.GeldLuft) return (true, braucht, da); if (art != Fahrtart.Expedition || da < braucht * R.MitHoffnungAb) return (false, braucht, da);
        var frist = Datum(Tag(ab) - R.FristExpedition); bool termin = new[] { K.Heute.Year, K.Heute.Year + 1 }.SelectMany(j => new[] { new DateOnly(j, 1, 31), new DateOnly(j, 9, 30) }).Any(t => t > K.Heute.AddDays(14) && t < frist); return (termin && K.Geld.KannBezahlen(wer, ziel, art, leute, ab, tage, plan), braucht, da);
    }

    /// <summary>
    /// Solange er an einem Buch schreibt oder Vorträge hält, nimmt er sich nichts Großes vor (P254, P293).
    /// Wann es passt: ein guter Monat, das Land offen, die Fristen noch zu schaffen, der Kalender frei und das Geld bis dahin da. Je später, desto mehr ist gespart (P217, P244).
    /// </summary>
    private (DateOnly Ab, int Braucht)? Termin(int wer, Denkstand k, Routenwahl x, Zielgewicht gewicht, int leute, int tage, int fruehestens, int spaetestens, out Fehlt fehlt, long ausser = 0, Aufstellung? plan = null, bool heimlich = false)
    {
        fehlt = Fehlt.Jahreszeit; var b = x.Berg; var art = Art(b); var w = Wesen(wer); bool traum = gewicht == Zielgewicht.Traum; int schreibt = gewicht >= Zielgewicht.Gross ? K.Ruhm.Vermarktungsarbeiten(wer).Select(v => v.Bis is { } e ? Tag(e) : 0).DefaultIfEmpty(0).Max() : 0; var gut = K.Zeit.GuteMonate(b.Id); int versuche = 0; Fehlt grund = Fehlt.Nichts; Reiseweg? weg = null; int wegJahr = 0;
        for (int d = fruehestens; d <= spaetestens && versuche < 8; d += 15)
        {
            // Geplant wird vom Gipfel zurück: Der Gipfeltag muss in die gute Zeit fallen (P244)
            var ab = Datum(HeuteNr + d); if (b.Abenteuer) { ab = Abenteuerstart(wer, b, ab); d = Tag(ab) - HeuteNr; if (d > spaetestens) break; } var gipfel = ab.AddDays((int)(tage * (art == Fahrtart.Expedition ? .7 : .3))); if (b.Abenteuer ? false : x.Winter ? !Winter(b, gipfel) : !gut.Contains(gipfel.Month)) continue; if (Tag(ab) <= schreibt) { grund |= Fehlt.Zeit; continue; } versuche++; if (weg is null || wegJahr != ab.Year) (weg, wegJahr) = (K.Zeit.Reise(wer, b.Id, ab), ab.Year); var r = weg; var bis = ab.AddDays(r.TageHin + tage + r.TageZurueck);
            if (!heimlich && !Darf(wer, b, ab) || !K.Expeditionen.PassKlappt(wer, wer, b.Id, ab) || K.Expeditionen.BebenSperre(b.Id, ab)) { grund |= Fehlt.Genehmigung; d += 60; continue; } var g = heimlich ? new Genehmigungsauskunft(Genehmigungsstand.Unnoetig) : K.Expeditionen.Genehmigung(wer, b.Id, ab, leute); if (g.Stand is Genehmigungsstand.Vergeben or Genehmigungsstand.Gesperrt) { grund |= Fehlt.Genehmigung; d += 45; continue; } if (g.Stand == Genehmigungsstand.Noetig && ab.AddMonths(-g.VorlaufMonate) < K.Heute) { grund |= Fehlt.Genehmigung; d = Math.Max(d, Tag(K.Heute.AddMonths(g.VorlaufMonate)) - HeuteNr - 15); continue; } if (K.Zeit.Sicherheit(b.Id, ab) == Unsicherheit.Krieg && !Mutig(w)) { grund |= Fehlt.Sicherheit; d += 90; continue; }
            if (!Kalenderfrei(wer, k, ab, bis, ausser)) { grund |= Fehlt.Zeit; continue; } if (!DarfFehlen(wer, ab, bis.AddDays(-1), gewicht)) { grund |= Fehlt.Zeit; continue; } var m = Geld(wer, b.Id, art, leute, ab, tage, traum, ausser, weg, plan); if (m.Ja) { fehlt = Fehlt.Nichts; return (ab, m.Braucht); }
            // Fehlt nur das Geld, zählt der Termin nicht zu den acht, denn gespart wird bis zu drei Jahre (P217). Er springt gleich so weit nach vorn, wie er mindestens noch sparen muss
            grund |= Fehlt.Geld; double imMonat = K.Geld.Ueberschuss(wer) * R.SparenMal, soll = m.Braucht * (art == Fahrtart.Expedition ? R.MitHoffnungAb : R.GeldLuft); if (imMonat <= 0) continue; versuche--; d += Math.Max(0, (int)Math.Min(4000, (soll - m.Da) / imMonat * 30.4 / 2) - 15);
        }
        if (grund != Fehlt.Nichts) fehlt = grund; return null;
    }

    // ---- Großes Projekt und Lebenstraum ----------------------------------------------------------------------------------------------------------------

    /// <summary>Vom Großen zum Kleinen (P217): Kann er seinen Traum schon angehen? Sonst nimmt er sich vor, was ihn ihm am nächsten bringt. Höchstens ein großes Projekt auf einmal.</summary>
    private void PlaneGrosses(int wer, Denkstand k, UInt128 w)
    {
        var verbaut = Fehlt.Nichts; PlaneGrosses(wer, k, w, ref verbaut);
        // Wer fürs Klettern lebt, wechselt den Beruf, sobald der ihm eine Tour verbaut, die er will (P228). Wem es sehr wichtig ist, der tut es nur für sein großes Ziel
        if (Bedeutung(wer) == Karriere.Bedeutung.Lebensinhalt && (verbaut & (Fehlt.Geld | Fehlt.Zeit)) != 0 && !k.Plaene.Any(p => p.Gewicht >= Zielgewicht.Gross) && HeuteNr - k.GefragtAm > 365) { k.GefragtAm = HeuteNr; K.Geld.BerufVerbautTour(wer, (verbaut & Fehlt.Geld) == 0); }
    }
    private void PlaneGrosses(int wer, Denkstand k, UInt128 w, ref Fehlt verbaut)
    {
        if (k.Plaene.Any(p => p.Art is Vorhabenart.Projekt or Vorhabenart.Traum or Vorhabenart.Erkundung) || K.Ruhm.Stand(wer) != Karrierestand.Aktiv && k.Traum is null) return; double fuehrung = K.Leute.Koennen(wer, Faehigkeit.Fuehrung); var fehlt = Fehlt.Nichts; Suche(wer, k, "");
        if (k.Traum is { } t && R.Ziel(t.Nr) is { Suche.AmBerg: true } z && TrautSichDran(wer, k, t, z, w))
        {
            foreach (var x in Traumrouten(wer, k, t, z, w).Take(4))
            {
                if (x.Berg.Expedition && fuehrung < R.NoetigeFuehrung(true, false, w)) { fehlt |= Fehlt.Fuehrung; Suche(wer, k, x.Berg.Id); continue; } if (!Vorbereitet(wer, k, w, x, Zielgewicht.Traum, out bool erkundet)) { if (erkundet) return; continue; } if (Nimm(wer, k, x, TraumOderVorher(z, x.Berg), out var f)) return; fehlt |= f; if (x.Berg.Expedition && (f & Fehlt.Geld) != 0) Suche(wer, k, x.Berg.Id);      // selbst kann er es nicht bezahlen, also fragt er, wer dort schon hindarf (P235)
            }
            // Das Können passt, das Geld oder die Zeit nicht: Wem es wichtig genug ist, der sucht sich einen anderen Beruf (P228)
            if ((fehlt & (Fehlt.Geld | Fehlt.Zeit)) != 0 && HeuteNr - k.GefragtAm > 365) { k.GefragtAm = HeuteNr; K.Geld.BerufVerbautTour(wer, (fehlt & Fehlt.Geld) == 0); }
        }
        if (K.Ruhm.Stand(wer) != Karrierestand.Aktiv) return; int mal = 0; foreach (var x in Projekte(wer, k, w))
        {
            if (x.Berg.Expedition && fuehrung < R.NoetigeFuehrung(true, false, w)) { if (k.Sucht.Length == 0) Suche(wer, k, x.Berg.Id); continue; }
            if (!TrautSichHin(wer, k, w, x, out bool erkundet)) { if (erkundet || ++mal >= 6) return; continue; }
            if (Nimm(wer, k, x, Vorhabenart.Projekt, out var g)) return; verbaut |= g; if (x.Berg.Expedition && (g & Fehlt.Geld) != 0 && k.Sucht.Length == 0) Suche(wer, k, x.Berg.Id); if (++mal >= 6) return;
        }
    }

    /// <summary>Eine Linie, an der er schon einmal umgekehrt ist, steht auf seiner Merkliste, auch wenn er kaum etwas davon gesehen hat. Deshalb gilt P222 auch bei Projekten. ANNAHME: Wie weit er kam, zählt noch nicht, denn der höchste Punkt ferner Expeditionen stimmt noch nicht (Anfrage 96).</summary>
    public bool KenntGenug(int wer, string ziel, string route) { var w = Wesen(wer); return R.Berg(ziel) is not { } b || Route(ziel, route) is not { } r || Unbekannt(wer, w, b, r.Route) <= R.Grau(w); }
    private bool TrautSichHin(int wer, Denkstand k, UInt128 w, Routenwahl x, out bool erkundet) => Vorbereitet(wer, k, w, x.Blick.Route.Bekannt ? x : x with { Unbekannt = Unbekannt(wer, w, x.Berg, x.Blick.Route) }, Zielgewicht.Gross, out erkundet);

    /// <summary>Wer etwas Großes will und es nicht leiten kann, schreibt die an, die dorthin fahren (P235, P241). Dafür muss er sie nicht kennen.</summary>
    private void Suche(int wer, Denkstand k, string ziel) { if (k.Sucht == ziel) return; if (k.Sucht.Length > 0) Streiche(_sucht, k.Sucht, wer); k.Sucht = ziel; if (ziel.Length > 0) Trage(_sucht, ziel, wer); }
    /// <summary>Wohin seine Freunde gern wollen. Dort ist es zu zweit schöner (P219).</summary>
    private HashSet<string> WillFreund(int wer) { var l = new HashSet<string>(StringComparer.Ordinal); foreach (int f in K.Beziehungen.Bekannte(wer)) if (_kopf.TryGetValue(f, out var k) && K.Beziehungen.Sympathie(wer, f) >= R.FreundAb) { if (k.Traum is { Berg.Length: > 0 } t) l.Add(t.Berg); foreach (var z in k.Kleine) if (z.Berg.Length > 0) l.Add(z.Berg); foreach (var m in k.Merkliste) l.Add(m.Ziel); } return l; }
    /// <summary>Was ihm für seinen Traum noch fehlt, übt er zuerst (P217).</summary>
    private Func<Fernroute, bool> Uebt(Denkstand k, Kraft kraft) { var z = k.Traum is { } t ? R.Ziel(t.Nr) : null; return z is { Koennen: "Eis" } && kraft.Eis < z.Stufe ? r => r.Eis >= kraft.Eis - 1 && r.Eis > 0 : z is { Koennen: "Fels" } && kraft.Fels < z.Stufe ? r => r.Fels >= kraft.Fels - 1 && r.Fels > 0 : _ => false; }

    /// <summary>Normal, wenn noch höchstens zwei Schritte fehlen. Bei den Abenteuern dürfen ihm in Ausdauer, Überleben, Orientierung und Nerven höchstens zwei Punkte fehlen.</summary>
    private bool TrautSichDran(int wer, Denkstand k, Vorsatzstand t, Zielangabe z, UInt128 w)
    {
        if (z.Suche.Abenteuer.Length > 0) return Abenteuerziele(wer, k, t, z, w).Any(); return SchritteZu(wer, k, z, t.EigeneArt == 3 ? 1 : 0) <= R.TrautSich(w) && (!z.Unmoeglich || Moeglich(wer, z));
    }

    private IEnumerable<Routenwahl> Traumrouten(int wer, Denkstand k, Vorsatzstand t, Zielangabe z, UInt128 w)
    {
        if (z.Suche.Abenteuer.Length > 0) return Abenteuerziele(wer, k, t, z, w); IEnumerable<Bergblick> wo = t.Berg.Length > 0 ? new[] { R.Berg(t.Berg) } : Erreichbar(wer, z).Where(b => !t.Geschafft.Any(g => g.Was == b.Id)); return wo.Take(40).Select(b => BesteRoute(wer, b.Id, Zielgewicht.Traum, z, t.EigeneArt, true)).OfType<Routenwahl>().OrderByDescending(x => x.Gefallen * (x.Berg.Wert / 50.0)).ThenBy(x => x.Berg.Nr);
    }

    /// <summary>
    /// Weiß er genug über die Linie (P225, P231)? Wenn nicht, fährt er erst zum Erkunden hin, falls sich das lohnt. Sonst entscheidet, wie viel er riskiert, ob er es trotzdem gleich versucht. Traut er sich nicht, kommt das nächste Ziel dran. Eine Erkundung ist eine gewöhnliche Tour am selben Berg, von der man die Wand sieht.
    /// </summary>
    private bool Vorbereitet(int wer, Denkstand k, UInt128 w, Routenwahl x, Zielgewicht gewicht, out bool erkundet)
    {
        erkundet = false; if (x.Unbekannt <= R.Grau(w)) return true; var bekannt = PlanB(wer, x.Berg.Id, w); int leute = Soll(x.Berg), tage = Bergtage(x.Berg.Id, x.Route); var ab = K.Heute.AddMonths(6); double kosten = Braucht(wer, x.Berg.Id, Art(x.Berg), leute, ab, tage);
        // Wie er wirklich fahren würde. Wer mit vielen Leuten und Hochträgern kommt, gibt viel mehr aus als vier, die nur nachsehen, und bei ihm lohnt es sich (Beispiel im Konzept bei P231). Wer ohnehin zu viert geht, fährt gleich richtig hin
        var gross = x.Berg.Expedition && !x.Allein && !ImKader(wer) ? K.Expeditionen.WieGehtEr(wer, x.Berg.Id, ab, tage, MehrGehtNicht(wer, x.Berg.Id, gewicht == Zielgewicht.Traum)) : null; if (gross is not null) kosten = Braucht(wer, x.Berg.Id, Art(x.Berg), gross.Kletterer, ab, tage, null, gross);
        var klein = x.Berg.Expedition ? K.Expeditionen.Stelle(Expeditionsart.Selbststaendig, wer, x.Berg.Id, ab, ErkundenZu) : null; if (bekannt is not null && R.Budget(kosten, Braucht(wer, x.Berg.Id, Art(x.Berg), klein?.Kletterer ?? leute, ab, Bergtage(x.Berg.Id, bekannt.Route), null, klein), false).Erkunden && Nimm(wer, k, bekannt, Vorhabenart.Erkundung, out _, 0, klein)) { erkundet = true; return false; }
        // Gibt es dort noch keine bekannte Route, geht er an der Linie selbst nachsehen, so weit es geht, und dreht um (P225, P231). Auch das lohnt sich nur, wenn es höchstens halb so viel kostet. ANNAHME: Er geht klein hin und schaut 14 Tage zu, so lange, bis man nichts Neues mehr sieht (P221)
        if (bekannt is null && !k.Angesehen.Contains(x.Route) && !K.Zeit.IstHausberg(wer, x.Berg.Id) && Nachsehen(wer, x, ab, klein) is var (kurz, kostet) && kurz < tage && R.Budget(kosten, kostet, false).Erkunden && Nimm(wer, k, x, Vorhabenart.Erkundung, out _, kurz, klein)) { erkundet = true; return false; } return R.FaehrtHin(kosten, Math.Max(0, K.Geld.Konto(wer)), gewicht, w, bekannt is not null, K.Zeit.IstHausberg(wer, x.Berg.Id));
    }
    /// <summary>Zu viert, wie im Beispiel im Konzept (P231).</summary>
    private const int ErkundenZu = 4;
    /// <summary>Hin, zuschauen, bis man nichts Neues mehr sieht, und zurück.</summary>
    public int NachsehenTage(string ziel) { double weg = Z.Anmarsch(ziel, K.Heute.Year, false, K.Kern.Marschregeln).Weg.Gehtage; return (int)Math.Ceiling(weg) + (int)Math.Ceiling(weg * FernR.RueckmarschMal) + Wissen.ZuschauenBis; }
    private (int Tage, double Kostet) Nachsehen(int wer, Routenwahl x, DateOnly ab, Aufstellung? klein)
    {
        int tage = NachsehenTage(x.Berg.Id); return (tage, Braucht(wer, x.Berg.Id, Art(x.Berg), klein?.Kletterer ?? Soll(x.Berg), ab, tage, null, klein));
    }
    private int Soll(Bergblick b) => b.Expedition ? R.ExpeditionLeute : R.TourLeute;

    /// <summary>
    /// Was ihn seinem Traum näher bringt (P217, P219): Touren mit ein oder zwei Schritten. Schließt eine nur einen Teil der Lücke, zählt sie nur mit diesem Teil.
    /// </summary>
    private IEnumerable<Routenwahl> Projekte(int wer, Denkstand k, UInt128 w)
    {
        var kraft = Kraefte(wer); var z = k.Traum is { } t ? R.Ziel(t.Nr) : null; int traut = R.TrautSich(w), luecke = z is null || z.FesteSchritte > 0 || z.Stufe == 0 ? 0 : SchritteZu(wer, k, z) - traut; var l = new List<Routenwahl>(); bool kader = ImKader(wer); var sinn = Sieht(wer, k, w, kraft); var freunde = WillFreund(wer); var weg = luecke > 0 ? Traumart(k) : 0;
        foreach (var b in MitBlatt)
        {
            if (b.Wert < 10 && !b.Expedition && K.Ruhm.SchonGeschafft(b.Id) || kader && !Darf(wer, b, K.Heute)) continue;
            foreach (var r in Machbar(k, b.Id))
            {
                if (Luft(kraft, b, r.Route) < R.ProjektLuftAb || WieGross(k, b, r, false, false, null, sinn.Arten | weg).Item2 != Zielgroesse.Gross) continue; bool alsWeg = weg != 0 && PasstZuIhm(k, sinn.Arten, b, r) < 1 && R.PasstZu(sinn.Arten | weg, b.Hoehe, r.Bigwall, r.Route.Eis > 0) >= 1; if (Bewerte(sinn, b, r, Zielgewicht.Gross, false, false, R.ProjektLuftAb, 0, alsWeg) is not { } x) continue; double teil = 1;
                if (luecke > 0) { var danach = new Denkstand { Stufe = Math.Max(k.Stufe, r.Stufe), Hoch = Math.Max(k.Hoch, (int)b.Hoehe), Kennt = k.Kennt | (b.Expedition ? Erstmal.Himalaya : 0) | (b.Patagonien ? Erstmal.Patagonien : 0) | (r.Bigwall ? Erstmal.Bigwall : 0) }; int zu = SchritteZu(wer, k, z!) - SchritteZu(wer, danach, z!); if (zu <= 0) continue; teil = Math.Min(1, zu / (double)luecke); }
                if (k.Kleine.Any(v => v.Berg == b.Id || v.Berg.Length == 0 && R.Ziel(v.Nr).Suche is { AmBerg: true, Berge.Length: > 0 } s && s.Berge.Contains(b.Id))) teil *= R.MalVorliebe; if (freunde.Contains(b.Id)) teil *= R.MalFreund; l.Add(x with { Gefallen = x.Gefallen * teil });
            }
        }
        // Was in seiner Reichweite liegt, sieht er zuerst, sonst fragt er bei jedem Berg der Welt nach dem Preis. Bei Gleichstand gilt der nähere
        bool frauen = K.Leute.WillFrauenexpedition(wer); return l.OrderByDescending(x => frauen && x.Berg.Expedition).ThenByDescending(x => x.Gefallen).ThenBy(x => Weit(wer, x.Berg)).ThenBy(x => x.Berg.Nr).DistinctBy(x => x.Berg.Id).Take(12);
    }

    private readonly Dictionary<(string Ort, string Land), float[]> _weit = new();
    /// <summary>Luftlinie vom Wohnort in km. Wohnort unbekannt heißt, die Mitte seines Landes.</summary>
    private float Weit(int wer, Bergblick b)
    {
        var x = Wer(wer); string dort = K.Zeit.WohntBei(wer); var ort = dort.Length > 0 ? ("bei " + dort, "") : (x.Heimat, x.Land); if (!_weit.TryGetValue(ort, out var l)) { if (dort.Length > 0) { var hier = R.Berg(dort).Info; _weit[ort] = l = R.Berge.Select(y => (float)Reiseregeln.Luftlinie(hier.Breite, hier.Laenge, y.Info.Breite, y.Info.Laenge)).ToArray(); return l[b.Nr]; } var p = Z.Reisen.Heimat(x.Heimat); var berge = K.Regeln.Berge.In(K.Regeln.LandDeutsch(x.Land)); double n = p?.Breite ?? (berge.Count > 0 ? berge[0].Breite : 47), o = p?.Laenge ?? (berge.Count > 0 ? berge[0].Laenge : 11); _weit[(x.Heimat, x.Land)] = l = R.Berge.Select(y => (float)Reiseregeln.Luftlinie(n, o, y.Info.Breite, y.Info.Laenge)).ToArray(); } return l[b.Nr];
    }

    /// <summary>Nimmt es sich vor, wenn in den nächsten drei Jahren alles zusammenpasst. Wer gefragt werden muss, erfährt es ein halbes Jahr vorher (P84).</summary>
    private bool Nimm(int wer, Denkstand k, Routenwahl x, Vorhabenart art, out Fehlt fehlt, int nurTage = 0, Aufstellung? klein = null)
    {
        int tage = nurTage > 0 ? nurTage : Bergtage(x.Berg.Id, x.Route), vorher = x.Berg.Expedition || x.Berg.Abenteuer ? R.FragtExpedition : R.FragtTour; var gewicht = art == Vorhabenart.Traum ? Zielgewicht.Traum : art == Vorhabenart.Erkundung ? Zielgewicht.Gross : Zielgewicht.Gross; Aufstellung? plan = null;
        // Zuerst der Stil, dann der Bedarf, dann der Termin (P243). Passt keine Art, bringt er sich in Position
        if (klein is not null) plan = klein; else if (x.Berg.Expedition && !x.Allein && !ImKader(wer) && K.Expeditionen.WieGehtEr(wer, x.Berg.Id, K.Heute.AddYears(1), tage, MehrGehtNicht(wer, x.Berg.Id, art == Vorhabenart.Traum)) is var plan0) { if (plan0 is null) { fehlt = Fehlt.Geld; return false; } plan = plan0; }
        // Wo man eine Genehmigung braucht, wird sie mit dem Vorlauf des Landes beantragt, spätestens einen Monat vor dem Fragen (P92)
        bool heimlich = false; vorher = Math.Max(vorher, Vorlauf(wer, x.Berg.Id)); int erstAb = GescheitertDort(wer, x.Berg) ? new DateOnly(K.Heute.Year + 1, 1, 1).DayNumber - HeuteNr : 0; int leute = x.Allein ? 1 : plan?.Kletterer ?? Soll(x.Berg); var t0 = Termin(wer, k, x, gewicht, leute, tage, Math.Max(erstAb, vorher + 5), R.VorausJahre * 365, out fehlt, 0, plan);
        // Auf erlaubtem Weg bekommt er ihn in drei Jahren nicht. Vielleicht versucht er es ohne (P281)
        if (t0 is null && (fehlt & Fehlt.Genehmigung) != 0 && !ImKader(wer) && K.Expeditionen.WuerdeHeimlich(wer, x.Berg.Id, K.Heute.AddMonths(6))) { heimlich = true; t0 = Termin(wer, k, x, gewicht, leute, tage, Math.Max(erstAb, R.FragtTour + 5), R.VorausJahre * 365, out fehlt, 0, plan, true); vorher = x.Berg.Expedition ? R.FragtExpedition : R.FragtTour; }
        if (t0 is not { } t) return false;
        if (art == Vorhabenart.Traum && k.Traum!.Route.Length > 0) k.Traum.Route = x.Route; MerkeVor(wer, k, new Planstand { Nr = _planNr++, Art = art, Ziel = x.Berg.Id, Route = x.Route, Ab = Tag(t.Ab), Tage = tage, Kosten = t.Braucht, Stil = plan is null ? -1 : (int)plan.Art, Heimlich = heimlich }, vorher); Melde(new ZielGesetzt(wer, new Vorsatz(art == Vorhabenart.Traum ? k.Traum!.Nr : 0, x.Berg.Id))); return true;
    }
    /// <summary>War er in diesem Jahr dort schon mit einer Expedition und kam niemand hinauf? Dann versucht er es frühestens im nächsten Jahr wieder (BERICHT_WM_EXPEDITIONEN Frage 4).</summary>
    private bool GescheitertDort(int wer, Bergblick b) => b.Expedition && DiesesJahrDort(wer, b.Id, K.Heute.Year);
    public bool DiesesJahrDort(int wer, string ziel, int jahr) { var l = K.Ruhm.TourenVon(wer); for (int i = l.Count - 1; i >= 0 && l[i].Tag.Year >= jahr; i--) if (l[i].Tag.Year == jahr && l[i].Ziel == ziel && l[i].Expedition && l[i].Leiter == wer && l[i].Oben.Count == 0) return true; return false; }
    /// <summary>So viele Tage vor der Abreise muss der Antrag gestellt sein, mit einem Monat Luft.</summary>
    private int Vorlauf(int wer, string ziel) { var g = K.Expeditionen.Genehmigung(wer, ziel, K.Heute.AddYears(1), 1); return g.Stand is Genehmigungsstand.Noetig or Genehmigungsstand.Vergeben && g.VorlaufMonate > 0 ? (g.VorlaufMonate + 1) * 31 : 0; }
    /// <summary>So viele Tage vorher wird es bei diesem Vorhaben ernst.</summary>
    private int Vorher(int wer, Planstand p) => Math.Max(R.Berg(p.Ziel) is { } z && (z.Expedition || z.Abenteuer) ? R.FragtExpedition : R.FragtTour, p.Heimlich ? 0 : Vorlauf(wer, p.Ziel));
    /// <summary>So viel bringt er für die Kasse in drei Jahren höchstens auf (P241), ohne Reise und eigene Ausrüstung. Ein Teil darf wie sonst auch von einer Stiftung oder einem Verlag kommen.</summary>
    private double MehrGehtNicht(int wer, string ziel, bool traum) { var ab = K.Heute.AddYears(R.VorausJahre); var r = K.Zeit.Reise(wer, ziel, ab); return Aufbringen(wer, Fahrtart.Expedition, ab, traum) / R.MitHoffnungAb - r.Kosten - K.Geld.FehlendeAusruestung(wer, ziel, Fahrtart.Expedition); }
    /// <summary>Wie diese geplante Tour aufgestellt sein soll, nichts, wenn es keine Expedition ist.</summary>
    private Aufstellung? PlanFuer(int wer, Planstand p) => p.Stil < 0 || !R.Berg(p.Ziel).Expedition ? null : K.Expeditionen.Stelle((Expeditionsart)p.Stil, wer, p.Ziel, Datum(p.Ab));
    private void MerkeVor(int wer, Denkstand k, Planstand p, int vorher) { p.Vormerkung = Merke(Datum(Math.Max(HeuteNr, p.Ab - vorher)), "planung/los", wer, p.Nr); k.Plaene.Add(p); }

    // ---- Normale Touren und Wochenenden (P85, P217) ------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Touren im nächsten halben Jahr. Man sucht, was ungefähr so schwer ist wie das eigene Können, und was man mag. Zuerst die Berge vor der Haustür und die eigene Liste, weiter weg nur, wenn Urlaub und Geld reichen.
    /// </summary>
    private void PlaneTouren(int wer, Denkstand k, UInt128 w, in Kraft kraft)
    {
        int soll = R.Touren(K.Ruhm.Stand(wer) == Karrierestand.Halbrente ? Karriere.Bedeutung.Hobby : Bedeutung(wer)) - k.Plaene.Count(p => p.Art == Vorhabenart.Tour); if (soll <= 0) return; var l = Tourziele(wer, k, w, kraft).ToList();
        for (int i = 0, mal = 0; i < l.Count && soll > 0 && mal < R.BergeGenau; i++)
        {
            var x = l[i]; mal++; int tage = Bergtage(x.Berg.Id, x.Route), ab = R.FragtTour + 1 + (int)Wuerfel.RandRange(60); if (Termin(wer, k, x, Zielgewicht.Normal, R.TourLeute, tage, ab, R.NeuNachdenken + 30, out _) is not { } t) continue;
            MerkeVor(wer, k, new Planstand { Nr = _planNr++, Art = Vorhabenart.Tour, Ziel = x.Berg.Id, Route = x.Route, Ab = Tag(t.Ab), Tage = tage, Kosten = t.Braucht }, R.FragtTour); soll--;
        }
    }

    /// <summary>Kennt er diesen Berg? Berühmte und nahe kennt jeder, von den kleinen weit weg nur einen Teil.</summary>
    private bool KenntBerg(int wer, Bergblick b, bool nah) => nah || b.Wert >= 50 || Fest("kennt", wer * 10_000 + b.Nr) < R.KenntKleine;

    private IEnumerable<Routenwahl> Tourziele(int wer, Denkstand k, UInt128 w, in Kraft kraft)
    {
        var l = new List<(Routenwahl X, double Wert)>(); var freunde = WillFreund(wer); var uebt = Uebt(k, kraft); var sinn = Sieht(wer, k, w, kraft); foreach (var b in MitBlatt)
        {
            if (b.Expedition) continue; double km = Weit(wer, b); bool nah = km < 190; if (km > 2500 && b.Wert < 50 || !KenntBerg(wer, b, nah)) continue; Routenwahl? best = null; foreach (var r in Machbar(k, b.Id)) if (Bewerte(sinn, b, r, Zielgewicht.Normal, false, false, R.ProjektLuftAb) is { Schritte: <= 2 } x && (best is null || x.Gefallen > best.Gefallen)) best = x; if (best is null) continue;
            // ANNAHME: Je weiter weg, desto seltener für eine normale Tour. Bei 500 km zählt ein Berg halb so viel wie vor der Haustür
            double m = best.Gefallen / (1 + km / 500); if (freunde.Contains(b.Id)) m *= R.MalFreund; if (uebt(best.Blick.Route)) m *= R.MalVorliebe; if (k.Kleine.Any(v => v.Berg == b.Id || v.Berg.Length == 0 && R.Ziel(v.Nr).Suche is { AmBerg: true } s && PasstFest(s, b) && (s.Gegend is not ("Heimat" or "Land" or "Fremd") || PasstBerg(wer, s, b)))) m *= R.MalVorliebe; l.Add((best, m));
        }
        var aus = l.OrderByDescending(x => x.Wert).ThenBy(x => x.X.Berg.Nr).Select(x => x.X); return Winterziel(wer, k, w, sinn) is { } winter ? aus.Prepend(winter) : aus;
    }
    /// <summary>Hat er sich eine Tour im Winter vorgenommen (P216) und noch keine im Plan, sucht er zuerst dafür die beste.</summary>
    private Routenwahl? Winterziel(int wer, Denkstand k, UInt128 w, Blick sinn)
    {
        if (sinn.NieWinter || !k.Kleine.Any(v => Imwinter(R.Ziel(v.Nr).Suche)) || k.Plaene.Any(p => p.Art == Vorhabenart.Tour && p.Ziel.Length > 0 && Winter(R.Berg(p.Ziel), Datum(p.Ab + p.Tage / 3)))) return null; Routenwahl? best = null; double wert = 0;
        foreach (var v in k.Kleine) { var s = R.Ziel(v.Nr).Suche; if (!Imwinter(s) || v.Geschafft.Any(g => g.Was == "j" + K.Heute.Year && K.Heute.Month < 9)) continue; foreach (var b in MitBlatt) { if (b.Expedition || !PasstBerg(wer, s, b)) continue; double km = Weit(wer, b); if (km > 2500 && b.Wert < 50 || !KenntBerg(wer, b, km < 190)) continue; foreach (var r in Machbar(k, b.Id)) if (r.Stufe >= s.StufeAb && r.Stufe <= s.StufeBis && Bewerte(sinn, b, r, Zielgewicht.Gross, true, false, R.ProjektLuftAb) is { } x && x.Gefallen / (1 + km / 500) is var g && g > wert) (best, wert) = (x, g); } }
        return best;
    }
    private static bool Imwinter(Zielsuche s) => s.AmBerg && (s.Wie & Zielart.Winter) != 0 && !s.Acht;

    private void PlaneWochenenden(int wer, Denkstand k)
    {
        int soll = R.Wochenenden(Bedeutung(wer)) - k.Plaene.Count(p => p.Art == Vorhabenart.Wochenende); for (int i = 0; i < soll; i++)
        {
            // An einem Donnerstag fällt die Entscheidung, nach Wetter und Laune
            int d = HeuteNr + 7 + (int)Wuerfel.RandRange(R.NeuNachdenken - 14); while (Datum(d).DayOfWeek != DayOfWeek.Thursday) d++; if (Datum(d).Month is 12 or 1 or 2 && !R.Hat(Wesen(wer), "mag winter") && Z.Reisen.Heimat(Wer(wer).Heimat) is not { Breite: < 0 }) d += 90; var p = new Planstand { Nr = _planNr++, Art = Vorhabenart.Wochenende, Ab = d + 2, Tage = 2 }; p.Vormerkung = Merke(Datum(d), "planung/los", wer, p.Nr); k.Plaene.Add(p);
        }
    }

    private readonly Dictionary<(string, Fahrzeug, int), (string Ziel, int Tage)[]> _wochenende = new();
    /// <summary>Freitagabend und Sonntagabend zählen je als halber Reisetag. Schafft er es an einem davon hin, bleiben zwei volle Klettertage, braucht er noch den Samstag, einer (P85).</summary>
    public string Wochenendroute(int wer, string ziel, int klettertage) => Routen(wer, ziel).FirstOrDefault(r => Route(ziel, r) is { } x && Tourtage(ziel, x.Route) <= klettertage) ?? "";
    public IReadOnlyList<(string Ziel, int Klettertage)> Wochenendziele(int wer)
    {
        var x = Wer(wer); var auto = K.Geld.Haushalt(wer).Fahrzeug; var key = (K.Zeit.WohntBei(wer) is { Length: > 0 } dort ? "bei " + dort : x.Heimat, auto, K.Heute.Year); if (_wochenende.TryGetValue(key, out var l)) return l; var aus = new List<(string, int)>();
        foreach (var b in MitBlatt) if (!b.Expedition && Weit(wer, b) <= 700) { var arten = K.Zeit.Reisearten(wer, b.Id, new DateOnly(K.Heute.Year, 6, 1), auto); if (arten.Count == 0 || K.Zeit.Anmarsch(b.Id, K.Heute.Year).Gehtage > .5) continue; double tage = arten.Min(a => a.Tage); if (tage <= .5) aus.Add((b.Id, 2)); else if (tage <= 1) aus.Add((b.Id, 1)); } return _wochenende[key] = aus.ToArray();
    }

    private Wetter? _wetter; private Vorhersage? _vorhersage;
    /// <summary>Sieht der Himmel dort für die nächsten Tage gut aus? So genau, wie der Wetterbericht im Radio und seine Erfahrung es hergeben.</summary>
    private bool SiehtGutAus(int wer, string ziel, int tage)
    {
        _vorhersage ??= new Vorhersage(_wetter = Wetter.Aus(K.Regeln.Daten, K.Saat), K.Regeln.Daten["werte_nach_jahr"]); if (_berichtVom != HeuteNr) { _bericht.Clear(); _berichtVom = HeuteNr; }
        var key = (Z.Zone(ziel), Wer(wer)[Faehigkeit.Risiko], tage); return _bericht.TryGetValue(key, out bool gut) ? gut : _bericht[key] = _vorhersage.Fuer(key.Item1, K.Heute, tage, Wetterquelle.Radio, key.Item2).Skip(1).All(p => p == Phase.Gut);
    }
    /// <summary>Der Wetterbericht von heute, je Gegend und danach, wie gut man ihn liest. Am selben Donnerstag fragen viele danach.</summary>
    private readonly Dictionary<(string, int, int), bool> _bericht = new(); private int _berichtVom;

    private void Wochenende(int wer, Denkstand k, Planstand p)
    {
        void Naechstes() { if (++p.Verschoben >= R.WartetWochenenden) { k.Plaene.Remove(p); return; } p.Ab += 7; p.Vormerkung = Merke(K.Heute.AddDays(7), "planung/los", wer, p.Nr); } var w = Wesen(wer); var kraft = Kraefte(wer); var sa = K.Heute.AddDays(2); if (!Kalenderfrei(wer, k, sa, sa.AddDays(2), p.Nr)) { Naechstes(); return; }
        Routenwahl? best = null; int klettertage = 0; double wert = 0; var sinn = Sieht(wer, k, w, kraft); bool kader = K.Expeditionen.StaatPlant(wer); foreach (var (ziel, tage) in Wochenendziele(wer))
        {
            var b = R.Berg(ziel); if (kader && !K.Zeit.IstHausberg(wer, ziel) || !K.Expeditionen.PassKlappt(wer, wer, ziel, sa) || K.Expeditionen.BebenSperre(ziel, sa) || !K.Zeit.GuteMonate(ziel).Contains(sa.Month) || !KenntBerg(wer, b, true) || !SiehtGutAus(wer, ziel, 4)) continue; foreach (var r in Machbar(k, ziel)) if (Tourtage(ziel, r.Route) <= tage && Bewerte(sinn, b, r, Zielgewicht.Normal, false, false, R.ProjektLuftAb) is { Schritte: <= 1 } x && x.Gefallen / (1 + Weit(wer, b) / 500) is var g && g > wert) (best, klettertage, wert) = (x, tage, g);
        }
        // Für einen einzelnen Klettertag fährt man schon am Freitag los
        if (best is null) { Naechstes(); return; } var ab = klettertage == 2 ? sa : sa.AddDays(-1); if (!Geld(wer, best.Berg.Id, Fahrtart.Tour, R.TourLeute, ab, klettertage, false, p.Nr).Ja) { Naechstes(); return; } if (klettertage == 1 && !DarfFehlen(wer, ab, ab.AddDays(2), Zielgewicht.Normal)) { Naechstes(); return; } (p.Ziel, p.Route, p.Ab, p.Tage) = (best.Berg.Id, best.Route, Tag(ab), klettertage); if (!Trommle(wer, k, p)) { p.Ziel = p.Route = ""; p.Ab = Tag(sa); Naechstes(); }
    }

    // ---- Es wird ernst: Leute fragen, prüfen, verschieben, absagen (P247) --------------------------------------------------------------------------------

    /// <summary>Jetzt müssen die Leute gefragt werden. Vorher schaut er noch einmal, ob alles passt.</summary>
    private void Losgehen(int wer, long nr)
    {
        if (!_kopf.TryGetValue(wer, out var k) || k.Plaene.FirstOrDefault(x => x.Nr == nr) is not { Fahrt: 0 } p) return; if (R.Finde(p.Ziel) is { } dort && Datum(p.Ab).Year == K.Heute.Year && GescheitertDort(wer, dort)) { Spaeter(wer, k, p); return; } if (!K.Leute.KannKlettern(wer) || K.Fahrten.Laufende(wer) is { } f && f.Rueckkehr >= Datum(p.Ab)) { Spaeter(wer, k, p); return; } if (p.Art == Vorhabenart.Wochenende) { Wochenende(wer, k, p); return; }
        var b = R.Berg(p.Ziel); var ab = Datum(p.Ab); var art = Art(b); if (ab < K.Heute || !K.Fahrten.Frei(wer, ab, ab.AddDays(p.Tage)) || !p.Heimlich && !Darf(wer, b, ab) || !K.Expeditionen.PassKlappt(wer, wer, b.Id, ab) || K.Expeditionen.BebenSperre(b.Id, ab) || K.Zeit.Sicherheit(b.Id, ab) == Unsicherheit.Krieg && !Mutig(Wesen(wer))) { Spaeter(wer, k, p); return; } var r = K.Zeit.Reise(wer, p.Ziel, ab);
        var plan = PlanFuer(wer, p); if (!Geld(wer, p.Ziel, art, plan?.Kletterer ?? Soll(b), ab, p.Tage, p.Art == Vorhabenart.Traum, p.Nr, null, plan).Ja || !DarfFehlen(wer, ab, ab.AddDays(r.TageHin + p.Tage + r.TageZurueck - 1), p.Gewicht) || !Trommle(wer, k, p)) Spaeter(wer, k, p);
    }

    /// <summary>Ein großes Projekt rückt ein Jahr nach hinten, einmal. Kleinere Touren fallen aus, dafür denkt er neu nach.</summary>
    private void Spaeter(int wer, Denkstand k, Planstand p)
    {
        if (p.Gewicht >= Zielgewicht.Gross && p.Verschoben == 0) { p.Verschoben = 1; p.Ab += 365; p.Vormerkung = Merke(Datum(Math.Max(HeuteNr + 1, p.Ab - Vorher(wer, p))), "planung/los", wer, p.Nr); return; } k.Plaene.Remove(p); if (k.Plaene.Count == 0) DenktNach(wer, 7 + (int)Wuerfel.RandRange(30));
    }

    /// <summary>
    /// Kurz vor dem Stichtag fragt der Leiter nach, ob bei allen das Geld da ist (P247). Fehlt es jemandem, sucht er Ersatz, macht es kleiner, verschiebt um ein Jahr und sagt erst dann ab. So platzt am Stichtag selbst fast nichts mehr.
    /// </summary>
    private void VorDerFrist(int nr)
    {
        if (K.Fahrten.Finde(nr) is not { Stand: Fahrtstand.Geplant } f || K.Leute.Startexpedition(nr) is not null) return; if (PruefTag(f) > HeuteNr) return; int tage = Tag(f.BergBis) - Tag(f.BergAb) + 1; if (f.Leute.Contains(K.Spieler) && K.SpielerLebt) MerktDerPartner(K.Spieler, f, Braucht(K.Spieler, f.Ziel, f.Art, f.Leute.Count, f.Abreise, tage)); bool Reicht(int w) => ImKader(w) || w == K.Spieler && SelbstDran(w) || Rechnet(w, f, tage);
        if (f.Art == Fahrtart.Abenteuer && !f.OhneNachschub && !SelbstDran(f.Leiter) && K.Kern.Nachschubfluege(f.Ziel, f.Abreise.Year) > 0 && !f.Leute.All(Reicht)) { K.Fahrten.StelleNachschub(f, true); tage = Tag(f.BergBis) - Tag(f.BergAb) + 1; /* länger weg kostet auch Lohn, hilft es nicht, bleibt es dabei */ if (!f.Leute.All(Reicht)) { K.Fahrten.StelleNachschub(f, false); tage = Tag(f.BergBis) - Tag(f.BergAb) + 1; } }
        foreach (int w in f.Leute.Where(w => w != f.Leiter && !Reicht(w)).ToArray()) { if (f.Stand != Fahrtstand.Geplant) return; Ersetze(f, w); } if (f.Stand != Fahrtstand.Geplant) return; if (!Reicht(f.Leiter) && !SelbstDran(f.Leiter)) {
            // Reicht es dem Leiter nicht, wird sie erst kleiner, dann ein Jahr später, und erst dann sagt er ab (P247)
            while (f.Art == Fahrtart.Expedition && K.Expeditionen.MachKleiner(nr)) if (Reicht(f.Leiter)) return; if (!Verschiebe(f)) K.Fahrten.SageAb(f, Platzgrund.KeinGeld); return;
        }
    }
    /// <summary>Sie fahren nur hin, um sich eine neue Linie anzusehen. Dafür stehen die Tage schon fest (P225, P231).</summary>
    private bool NurAnsehen(Fahrt f) => (_fahrten.GetValueOrDefault(f.Nr)?.Art == Vorhabenart.Erkundung || K.Expeditionen.IstErkundung(f.Nr)) && Route(f.Ziel, f.Route) is { Route.Bekannt: false };
    /// <summary>
    /// Steht das Team, rechnet der Leiter zuhause aus, wie lange sie am Berg brauchen, und so lange bleiben sie auch (P98, P172, BERICHT_WM_EXPEDITIONEN Frage 3). Findet er keinen Plan, sagt er ab. Dasselbe plant der Spieler auf seiner Seite selbst.
    /// Länger als erlaubt bleibt niemand. Kann jemand dann nicht so lange, bleibt es bei den alten Tagen.
    /// </summary>
    private void RechnetAus(int nr)
    {
        if (K.Fahrten.Finde(nr) is not { Stand: Fahrtstand.Geplant } f || NurAnsehen(f) || RechenTag(f) > HeuteNr || K.Leute.Startexpedition(nr) is not null) return; if (f.Art != Fahrtart.Expedition || SelbstDran(f.Leiter) || K.Fern.TageNachPlan(f) is not { } oben) return; if (oben <= 0) oben = AndererWeg(f); if (oben <= 0) { K.Fahrten.SageAb(f, Platzgrund.KeinPlan); return; }
        double gehtage = K.Zeit.Reise(f.Leiter, f.Ziel, f.Abreise).Gehtage; int tage = (int)Math.Ceiling(gehtage) + oben + (int)Math.Ceiling(gehtage * FernR.RueckmarschMal); if (K.Expeditionen.Genehmigung(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count).Wochen is > 0 and var wochen) tage = Math.Min(tage, wochen * 7);
        if (tage != Tag(f.BergBis) - Tag(f.BergAb) + 1) K.Fahrten.Verschiebe(f, f.Abreise, tage);
    }
    /// <summary>Für seinen Weg findet sich kein Plan. Bevor er alles absagt, sieht er sich die anderen an, die ihm auch gefallen (STABIL). Sein Traum und sein Projekt bleiben, wie sie sind.</summary>
    private int AndererWeg(Fahrt f)
    {
        if (_fahrten.GetValueOrDefault(f.Nr) is { Art: Vorhabenart.Projekt or Vorhabenart.Traum }) return 0;
        string alt = f.Route; foreach (var r in Routen(f.Leiter, f.Ziel).Where(r => r != alt).ToArray()) { K.Fahrten.SetzeZiel(f, f.Ziel, r); if (K.Fern.TageNachPlan(f) is > 0 and var t) return t; }
        K.Fahrten.SetzeZiel(f, f.Ziel, alt); return 0;
    }
    /// <summary>Hat er jetzt, was er am Stichtag zahlen muss?</summary>
    private bool Rechnet(int w, Fahrt f, int tage)
    {
        bool traum = K.Planung.Lebenstraum(w)?.Berg == f.Ziel; int da = (int)Eigenes(w, f.Art, traum) + ((f.Art == Fahrtart.Expedition || traum) && K.Beziehungen.GeldGrenze(w, traum) >= (int)Geldstufe.Kredit ? K.Geld.TrautSichKredit(w, traum) : 0); int braucht = Braucht(w, f.Ziel, f.Art, f.Leute.Count, f.Abreise, tage, null, K.Expeditionen.Von(f.Nr), K.Expeditionen.Abgemacht(f.Nr, w)?.Geld is Beitragsart.Eingeladen or Beitragsart.Pro ? 0 : -1) - K.Geld.FehlendeAusruestung(w, f.Ziel, f.Art); return da >= braucht || f.Art == Fahrtart.Expedition && K.Geld.Vertraege(w).Sum(v => v.BeitragRest) + da >= braucht;
    }

    /// <summary>Auf diesen Tag, wenn dann alle können. Auch das geht nur einmal (P247).</summary>
    public bool VerschiebeAuf(int fahrtNr, DateOnly ab)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { Stand: Fahrtstand.Geplant } f) return false; var n = _fahrten.GetValueOrDefault(f.Nr) ?? new Fahrtnotiz(0, Vorhabenart.Tour, 0); if (!Verschiebbar(f, n)) return false; _fahrten[f.Nr] = n with { Verschoben = 1 }; if (K.Fahrten.Verschiebe(f, ab).Count == 0) return true; _fahrten[f.Nr] = n; return false;
    }
    /// <summary>In einem Jahr ist das Land vielleicht zu. Dann hilft auch kein Verschieben (REDWM 16).</summary>
    private bool DannOffen(Fahrt f) => K.Expeditionen.Genehmigung(f.Leiter, f.Ziel, f.Abreise.AddYears(1), f.Leute.Count).Stand != Genehmigungsstand.Gesperrt;
    public bool VerschiebeUmEinJahr(int fahrtNr) => K.Fahrten.Finde(fahrtNr) is { Stand: Fahrtstand.Geplant } f && Verschiebe(f);
    public bool GehtEinJahrSpaeter(int fahrtNr) => K.Fahrten.Finde(fahrtNr) is { Stand: Fahrtstand.Geplant } f && Verschiebbar(f, _fahrten.GetValueOrDefault(f.Nr)) && DannOffen(f) && f.Leute.All(w => K.Fahrten.Frei(w, f.Abreise.AddYears(1), f.Rueckkehr.AddYears(1), f));
    private static bool Verschiebbar(Fahrt f, Fahrtnotiz? n) => (n?.Verschoben ?? 0) == 0 && (f.Art == Fahrtart.Expedition || n?.Art is Vorhabenart.Projekt or Vorhabenart.Traum or Vorhabenart.Erkundung);
    /// <summary>Ein Jahr später, wenn dann alle können. Geht nur einmal (P247).</summary>
    private bool Verschiebe(Fahrt f)
    {
        return DannOffen(f) && VerschiebeAuf(f.Nr, f.Abreise.AddYears(1));
    }

    private void NaechstesJahr(Fahrt f, Fahrtnotiz n)
    {
        int wer = f.Leiter; if (!_kopf.TryGetValue(wer, out var k) || SelbstDran(wer) || k.Plaene.Any(p => p.Gewicht >= Zielgewicht.Gross) || !K.Leute.KannKlettern(wer) && K.Leute.KrankBis(wer) is null) return; var ab = f.Abreise.AddYears(1); if (ab < K.Heute) return; MerkeVor(wer, k, new Planstand { Nr = _planNr++, Art = n.Art, Ziel = f.Ziel, Route = f.Route, Ab = Tag(ab), Tage = Tag(f.BergBis) - Tag(f.BergAb) + 1, Verschoben = 1, Kosten = Braucht(wer, f.Ziel, f.Art, Math.Max(2, f.Leute.Count), ab, Tag(f.BergBis) - Tag(f.BergAb) + 1) }, Math.Max(f.Art == Fahrtart.Expedition ? R.FragtExpedition : R.FragtTour, Vorlauf(wer, f.Ziel)));
    }

    // ---- Wo und wovon man lebt (P268) -----------------------------------------------------------------------------------------------------------------

    private Dictionary<(string, Kletterart), double[]>? _orte;
    /// <summary>
    /// Wie viel es rund um jeden Wohnort zu klettern gibt, getrennt nach Fels, Eis und Allgemeinem. Es zählt nur, was zu seiner Art passt (P350). Einmal gerechnet, bis in der Nähe eine neue Route dazukommt.
    /// </summary>
    private double[] RundUm(string ort, Kletterart er)
    {
        _orte ??= new(); if (_orte.TryGetValue((ort, er), out var l)) return l; l = new double[3]; if (Z.Reisen.Heimat(ort) is { } p) foreach (var b in MitBlatt) if (Math.Abs(b.Info.Breite - p.Breite) < 2.5 && Z.Reisen.Fahrweg(Reiseregeln.Luftlinie(p.Breite, p.Laenge, b.Info.Breite, b.Info.Laenge)) <= Z.Reisen.HausbergeKm) { double wert = Math.Sqrt(b.Wert); foreach (var r in Routen(b.Id)) if (r.Route.Bekannt) { double gilt = wert * R.PasstZu(er, b.Hoehe, r.Bigwall, r.Route.Eis > 0); l[0] += r.Route.Fels >= 5 ? gilt : 0; l[1] += r.Route.Eis >= 3 ? gilt : 0; l[2] += gilt; } } return _orte[(ort, er)] = l;
    }
    private void VergissOrte(string ziel) { if (_orte is null || R.Finde(ziel) is not { } b) return; foreach (var x in _orte.Keys.Where(x => Z.Reisen.Heimat(x.Item1) is { } p && Math.Abs(b.Info.Breite - p.Breite) < 2.5).ToArray()) _orte.Remove(x); }
    private double RundUm(int wer, string ort) { var k = Wer(wer); var l = RundUm(ort, Arten(wer, _kopf[wer])); return k.Schwerpunkt switch { Schwerpunkt.FelsBigWall => l[0] * 2, Schwerpunkt.EisMixed => l[1] * 2, _ => l[2] }; }

    /// <summary>
    /// Wer fürs Klettern lebt, zieht dorthin, wo rund um den Ort am meisten zu holen ist. Wem es sehr wichtig ist, der zieht näher an die Berge, wenn er dieselbe Stelle behält. Wegen eines Hobbys zieht niemand um. Höchstens alle drei Jahre.
    /// </summary>
    public string? WillUmziehen(int wer)
    {
        var b = Bedeutung(wer); if (b == Karriere.Bedeutung.Hobby || ImKader(wer) || !Klettert(wer) || K.Leute.WohntDortSeit(wer).AddYears(R.UmziehenJahre) > K.Heute || K.Ruhm.Stand(wer) != Karrierestand.Aktiv || K.Bestand.Alter(wer) < 18) return null; string daheim = Wer(wer).Heimat; double hier = RundUm(wer, daheim); double wert = Math.Max(20, hier * R.UmziehenMal); bool familie = K.Beziehungen.HatPartner(wer) || K.Beziehungen.Kinder(wer) > 0;
        // Ohne Erspartes geht es nirgendwohin. Sonst schaut er zuerst dort, wo am meisten los ist, und nimmt das Erste, was geht
        var h = K.Geld.Haushalt(wer); double monat = h.Wohnkosten + h.Leben + h.Raten, frei = K.Geld.Konto(wer) - Zurueckgelegt(wer); if (frei < R.UmziehenGeldMonate / 2 * monat) return null; int personen = 1 + (K.Beziehungen.HatPartner(wer) ? 1 : 0) + K.Beziehungen.Kinder(wer);
        foreach (var (ort, _) in K.Leute.Wohnorte.Select(o => (Ort: o, Wert: RundUm(wer, o))).Where(o => o.Wert > wert).OrderByDescending(o => o.Wert)) { var u = K.Leute.Umzug(wer, ort, personen: personen); if (!u.Geht || u.Ausland && familie || b == Karriere.Bedeutung.SehrWichtig && !u.StelleBleibt || familie && !u.StelleBleibt || frei < u.Zusammen + (u.MonateOhneLohn + R.UmziehenGeldMonate / 2) * monat) continue; return ort; } return null;
    }
    private void WoLeben(int wer) { if (WillUmziehen(wer) is { } ort && K.Beziehungen.ZiehtMit(wer, ort)) K.Leute.PlaneUmzug(wer, ort); }
}
