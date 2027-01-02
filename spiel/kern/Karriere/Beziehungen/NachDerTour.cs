using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Beziehungen;

// Was eine gemeinsame Tour ändert: Freundschaft, Ruf, wer davon hört und wen man dort kennenlernt (P49, P87, P130)
public sealed partial class Beziehungsthema
{
    /// <summary>Was sich unterwegs zwischen zweien geändert hat, bis die Fahrt vom Berg zurück ist.</summary>
    private readonly List<(int Fahrt, int Wer, int Zu, double V, double S)> _folgen = new();
    /// <summary>Was heute jemand am Berg gelernt hat. Kommt am selben Tag wie die Heimkehr.</summary>
    private readonly Dictionary<int, IReadOnlyList<Fern.Lernstoff>> _gelernt = new();
    private int _gelerntAm;
    private void Frisch() { if (_gelerntAm == Tag) return; _gelerntAm = Tag; _gelernt.Clear(); }
    private void MerkeFolge(Fahrt f, int wer, int zu, double v, double s)
    {
        int i = _folgen.FindIndex(x => x.Fahrt == f.Nr && x.Wer == wer && x.Zu == zu);
        if (i < 0) _folgen.Add((f.Nr, wer, zu, v, s)); else _folgen[i] = (f.Nr, wer, zu, _folgen[i].V + v, _folgen[i].S + s);
    }

    private void VerbindeTouren()
    {
        Auf<AmBergGelernt>(m => { Frisch(); _gelernt[m.Wer] = m.Was; });
        Auf<VomBergZurueck>(m => { Frisch(); Zurueck(m.Fahrt, m.Ergebnis); });
        Auf<AnlaesseAmBerg>(m => VomBerg(m.Fahrt, m.Alle)); Auf<FahrtVorbei>(m => { _folgen.RemoveAll(x => x.Fahrt == m.Fahrt.Nr); _liessZurueck.RemoveWhere(x => x.Fahrt == m.Fahrt.Nr); });       // was danach noch auf der Heimreise geschah
        Auf<Geburtstag>(m => { if (Lebt(m.Wer)) HoertEsAnders(m.Wer); if (!IstSpieler(m.Wer) && Lebt(m.Wer)) { ImKlettergarten(m.Wer, GartentageImJahr(m.Wer)); JahrPrivat(m.Wer); } });
        Faellig("beziehungen/tag", _ => { MerkeSpielertag(); TagDesSpielers(); });
        Auf<WeltSteht>(_ => { if (K.SpielerLebt) MerkeSpielertag(); foreach (var p in K.Bestand.Lebende) if (K.Geld.Haushalt(p.Nummer).Wohnung == Wohnung.Camping) _camper.Add(p.Nummer); });
        Auf<WohnungGewechselt>(m => { if (m.Neu == Wohnung.Camping) _camper.Add(m.Wer); else _camper.Remove(m.Wer); });
    }

    /// <summary>Wer heute vom Berg meldet, dass ihn jemand zurückgelassen hat. Bis zur Heimkehr kann gespeichert werden (REDWM 9).</summary>
    private readonly SortedSet<(int Fahrt, int Von)> _liessZurueck = new();
    /// <summary>Einzelne Anlässe, die mehr heißen als eine Zahl (Anfrage 57). Um den Platz im Gipfelteam gebracht zu werden ist eine unfaire Niederlage (P130), und ein gebrochenes Wort bleibt am Ruf hängen.</summary>
    private void VomBerg(Fahrt f, IReadOnlyList<Notfall.Berganlass> alle)
    {
        foreach (var a in alle.Distinct())
        {
            if (a.Wem <= 0 || a.Von <= 0 || !Lebt(a.Wem) || !Lebt(a.Von)) continue;
            switch (a.Art)
            {
                case Notfall.Berganlassart.PlatzUnfair: Verliert(a.Wem, a.Von, Verlorenart.Unfair, IstWichtig(a.Wem, f.Ziel), true); break;
                case Notfall.Berganlassart.PlatzFair: Verliert(a.Wem, a.Von, Verlorenart.Fair, IstWichtig(a.Wem, f.Ziel), true); break;
                case Notfall.Berganlassart.AbspracheGebrochen: RufVon(a.Von).Bruch = Tag; break;
                case Notfall.Berganlassart.Zurueckgelassen: _liessZurueck.Add((f.Nr, a.Von)); break;
            }
        }
    }

    public void Gescheitert(Fahrt f, Umkehrgrund grund)
    {
        var da = f.Leute.Where(Lebt).ToArray();
        if (grund is Umkehrgrund.Wetter or Umkehrgrund.Verhaeltnisse) { foreach (int a in da) foreach (int b in da) if (a != b) Aendere(a, b, D.AmWetterGescheitert.V, D.AmWetterGescheitert.S); }
        else if (grund is Umkehrgrund.ZuSpaet or Umkehrgrund.Vorraete && da.Contains(f.Leiter)) foreach (int a in da) if (a != f.Leiter) Aendere(a, f.Leiter, D.DurchIhnGescheitert.V, D.DurchIhnGescheitert.S);
    }
    public void HatEntdeckt(int leiter, int wer) { if (leiter != wer && Lebt(leiter) && Lebt(wer)) Aendere(wer, leiter, D.Entdeckt.V, D.Entdeckt.S); }

    private void Zurueck(Fahrt f, Bergergebnis e)
    {
        var da = f.Leute.Where(Lebt).ToArray();
        for (int i = 0; i < da.Length; i++)
            for (int j = i + 1; j < da.Length; j++) { WarenZusammen(da[i], da[j], f); Bemerkt(da[i], da[j], f, e); }
        BekannteTat(f, e, da);
        RufNachTour(f, da); NachLawinen(f, da);
        // Gerechnet wird erst alles Eigene, dann hören es die Freunde
        foreach (var (_, wer, zu, v, s) in _folgen.Where(x => x.Fahrt == f.Nr).ToArray()) { ErzaehltFreunden(f, wer, zu, v, s); BereutStreit(wer, zu, s); }
        for (int i = 0; i < da.Length; i++) for (int j = i + 1; j < da.Length; j++) Pruefe(da[i], da[j]);
        Nachbarn(f, da);
        NachTourPrivat(f, e, da);
        _folgen.RemoveAll(x => x.Fahrt == f.Nr);
        foreach (int w in f.Leute) _gelernt.Remove(w);
    }

    private void WarenZusammen(int a, int b, Fahrt f)
    {
        LerntKennen(a, b, Kennenlernort.Tour);
        var p = NimmPaar(a, b); if (p.Touren == 0 && K.SpielerLebt && (IstSpieler(a) || IstSpieler(b))) MerktWieGutErIst(IstSpieler(a) ? b : a);
        if (p.Touren == 0) p.Erste = Tag;
        else if (Tag - p.Letzte > D.Einschaetzen.Jahre * 365) p.Kam = Veraltet(p.Kam);
        p.Touren++; p.Letzte = Tag;
        if (f.Art != Fahrtart.Expedition && f.Leute.Count <= D.Seilpartner.Team) p.AmSeil++;
        // Es zählen nur die Fähigkeiten, die auf der Tour vorkamen (P305)
        foreach (int f2 in KamVor(a).Union(KamVor(b))) p.KommtVor(f2);
    }

    /// <summary>Welche Fähigkeiten auf dieser Tour vorkamen, nach dem, was er dort gelernt hat. ANNAHME: Ohne Angabe vom Berg zählen Fels, Ausdauer und Orientierung.</summary>
    private IEnumerable<int> KamVor(int wer) => _gelernt.TryGetValue(wer, out var l) ? l.Select(x => (int)x.Faehigkeit) : OhneAngabe;
    private static readonly int[] OhneAngabe = { (int)Faehigkeit.Fels, (int)Faehigkeit.Ausdauer, (int)Faehigkeit.Orientierung };
    /// <summary>Nach fünf Jahren ohne Tour weiß man es nicht mehr genau, alles fällt auf eine Tour zurück (P305).</summary>
    private static int Veraltet(int kam) { int n = 0; for (int f = 0; f < Begriffe.AnzahlFaehigkeiten; f++) if ((kam >> 2 * f & 3) > 0) n |= 1 << 2 * f; return n; }

    // ---- Ruf als Partner (P130) -----------------------------------------------------------------------------------------------------------------

    private Rufstand RufVon(int wer) => _ruf.Finde(wer) ?? (_ruf[wer] = new Rufstand());

    /// <summary>Hält er ihn für schuldig? Er erkennt es so gut, wie er Gefahren erkennt: mit 3 in der Hälfte der Fälle, mit 5 in zwei Dritteln, ab 10 immer. Sonst hält er ihn ab Vertrauen 50 für unschuldig.</summary>
    private bool Haelt(int wer, int ueber, Fahrt f) => _folgen.Any(x => x.Fahrt == f.Nr && x.Wer == wer && x.Zu == ueber && x.V < 0 && x.S < 0) || Fest("erkennt", wer * 9973 + ueber, f.BergAb) < Erkennt(wer) || Vertrauen(wer, ueber) < D.Berg.UnschuldigAb;
    /// <summary>Ein Anlass zählt, wenn mindestens die Hälfte derer, die dabei waren und leben, ihn so sieht.</summary>
    private void RufNachTour(Fahrt f, int[] da)
    {
        if (da.Length < 2) return;
        foreach (int w in da)
        {
            var andere = _folgen.Where(x => x.Fahrt == f.Nr && x.Zu == w).ToArray();
            bool Sehen(Func<(int Fahrt, int Wer, int Zu, double V, double S), bool> so) => andere.Count(so) >= Math.Max(1, D.Ruf.Anteil * (da.Length - 1));
            // Wer dabei war und lebt, muss es selbst so sehen. Erkennt er es nicht, entscheidet sein Vertrauen (P130). Weiß es keiner, redet auch keiner
            bool WeissDavon(int von) => da.Count(x => x != von && Haelt(x, von, f)) >= Math.Max(1, D.Ruf.Anteil * (da.Length - 1));
            var r = RufVon(w); bool schlecht = false;
            // ANNAHME: Der Berg meldet je Paar nur die Summe. Beim Leiter ist ein großer Verlust an Vertrauen schlechte Führung, bei allen anderen Eigennutz
            if (_liessZurueck.Remove((f.Nr, w)) && WeissDavon(w) || Sehen(x => x.V <= D.Rufanlass.ZurueckV && x.S <= D.Rufanlass.ZurueckS && w != f.Leiter)) { r.Zurueckgelassen++; schlecht = true; }
            else if (w == f.Leiter && Sehen(x => x.V <= D.Rufanlass.Ruecksicht * D.Berg.DabeiMal)) { r.Ruecksichtslos.Add(Tag); schlecht = true; }
            else if (Sehen(x => x.V <= D.Rufanlass.Egoistisch * D.Berg.DabeiMal && x.S <= D.Rufanlass.Egoistisch * D.Berg.DabeiMal)) { r.Egoistisch.Add(Tag); schlecht = true; }
            // Zu zweit führt man niemanden. Für den Ruf zählt es erst ab zwei anderen (FIX-11), schlechte Führung aber immer
            if (w == f.Leiter) r.Geleitet = schlecht ? 0 : r.Geleitet + (f.Leute.Count >= 3 ? 1 : 0);
            if (!schlecht) r.GuteTouren++;
            Vergesse(r);
        }
    }
    /// <summary>Kunden gehören zu keinem Bekanntenkreis, erzählt wird es trotzdem. Einmal zählt wie einmal schlecht geführt, egal wie viele es waren, beim zweiten Mal gilt er als rücksichtslos. Ihn selbst belastet es so viel, wie gegen die eigene Art zu handeln. ANNAHME (Anfrage 115)</summary>
    public void KundenTot(int fuehrer, int tote, string ziel)
    {
        if (tote <= 0 || !Lebt(fuehrer)) return; var r = RufVon(fuehrer); r.Ruecksichtslos.Add(Tag); r.Geleitet = 0; Vergesse(r); K.Leute.Belastet(fuehrer, D.GegenDieArt); K.Geld.KeineKunden(fuehrer);
        if (IstSpieler(fuehrer)) Schreibe(0, TextRef.Von(Ruf(fuehrer) == Partnerruf.Ruecksichtslos ? "karriere_beziehungen.kunden_tot_ruf" : "karriere_beziehungen.kunden_tot", ("tote", tote), ("ziel", K.Regeln.Berge[ziel].Name)));
    }
    private void Vergesse(Rufstand r) { int ab = K.Heute.AddYears(-D.Ruf.Jahre).DayNumber; r.Ruecksichtslos.RemoveAll(x => x < ab); r.Egoistisch.RemoveAll(x => x < ab); }

    public Partnerruf Ruf(int wer)
    {
        if (_ruf.Finde(wer) is not { } r) return Partnerruf.Keiner;
        int ab = K.Heute.AddYears(-D.Ruf.Jahre).DayNumber;
        if (r.Zurueckgelassen >= D.Schlechte[Partnerruf.LaesstLeuteZurueck].Mal) return Partnerruf.LaesstLeuteZurueck;
        if (r.Ruecksichtslos.Count(x => x >= ab) >= D.Schlechte[Partnerruf.Ruecksichtslos].Mal) return Partnerruf.Ruecksichtslos;
        if (r.Egoistisch.Count(x => x >= ab) >= D.Schlechte[Partnerruf.Egoistisch].Mal) return Partnerruf.Egoistisch;
        if (r.Geleitet >= D.GuterLeiter.Touren) return Partnerruf.GuterLeiter;
        return r.GuteTouren >= D.Zuverlaessig.Touren && (r.Bruch == 0 || r.Bruch < K.Heute.AddYears(-D.Zuverlaessig.Jahre).DayNumber) ? Partnerruf.Zuverlaessig : Partnerruf.Keiner;
    }
    private double Rufwert(Partnerruf r) => r switch { Partnerruf.Keiner => D.Berg.Grundwert, Partnerruf.Zuverlaessig => D.Zuverlaessig.Vertrauen, Partnerruf.GuterLeiter => D.GuterLeiter.Vertrauen, _ => D.Schlechte[r].Vertrauen };

    /// <summary>Jeder, der jemanden kennt, der dabei war. Ab Ansehen 300 die ganze Szene.</summary>
    public bool KenntRuf(int wer, int ueber)
    {
        if (K.Bestand.Finde(ueber) is null || wer == ueber) return false;
        if (FindePaar(wer, ueber) is { Touren: > 0 } || K.Ruhm.Ansehen(ueber) >= D.Ruf.Ansehen) return true;
        if (_kennt.Finde(wer) is not { } b) return false;
        foreach (var k in b.Leute) if (FindePaar(k.Wer, ueber) is { Touren: > 0 }) return true;
        return false;
    }

    // ---- Wer nur davon hört (P49, P130) ------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Enge Freunde und Familie des Betroffenen, die nicht dabei waren, übernehmen sein Urteil und reagieren mit 30 %. Wer dem anderen mehr vertraut als dem, der es erzählt, glaubt es nicht.
    /// ANNAHME: Das gilt nur, wenn sie den anderen selbst kennen. Alle übrigen merken es an seinem Ruf.
    /// </summary>
    private void ErzaehltFreunden(Fahrt f, int wer, int zu, double v, double s)
    {
        if (Math.Min(v, s) > -D.Weitererzaehlt.Schlecht && s < D.Weitererzaehlt.Gut || _kennt.Finde(wer) is not { } b) return;
        foreach (int x in b.Leute.Select(k => k.Wer).ToArray())
        {
            if (x == zu || f.Leute.Contains(x) || !Lebt(x) || !Nahe(wer, x) || !Kennt(x, zu)) continue;
            if (s < 0 && Vertrauen(x, zu) > Vertrauen(x, wer)) continue;
            // Hört er zwei Fassungen, glaubt er dem, dem er mehr vertraut, auch wenn die zweite erst später kommt
            int[] anders = s < 0 ? f.Leute.Where(w => w != wer && w != zu && Lebt(w) && !_folgen.Any(y => y.Fahrt == f.Nr && y.Wer == w && y.Zu == zu && y.S < 0)).ToArray() : Array.Empty<int>(); int alt = _gehoert.FindIndex(y => y.Fahrt == f.Nr && y.Wer == x && y.Zu == zu);
            if (alt >= 0) { if (Vertrauen(x, wer) <= Vertrauen(x, _gehoert[alt].Von)) continue; NimmtZurueck(alt); } if (anders.Any(w => Nahe(w, x) && Vertrauen(x, w) > Vertrauen(x, wer))) continue;
            double dv = v * D.Berg.GehoertMal, ds = s * D.Berg.GehoertMal; if (_gehoert.Count >= 500) _gehoert.RemoveAt(0); _gehoert.Add(new Gehoert(f.Nr, x, zu, wer, dv, ds, Tag, anders)); Wirkt(x, zu, dv, ds);
            if (IstSpieler(x)) SchreibeGehoert(wer, zu, s > 0);
            Pruefe(x, zu);
        }
    }

    /// <summary>Was jemand nur vom Hörensagen weiß, von wem er es hat, und wer dabei war und es anders sieht.</summary>
    private readonly List<Gehoert> _gehoert = new();
    private void NimmtZurueck(int i) { var g = _gehoert[i]; _gehoert.RemoveAt(i); if (!Lebt(g.Zu) || !Lebt(g.Wer)) return; Wirkt(g.Wer, g.Zu, -g.V, -g.S); if (IstSpieler(g.Wer) && g.S < 0) Schreibe(g.Zu, TextRef.Von("karriere_beziehungen.gehoert_anders", ("ueber", Name(g.Zu)))); }
    /// <summary>Inzwischen vertraut er einem, der dabei war und es anders erzählt, mehr als dem, von dem er es hat. Nachgesehen wird an seinem Geburtstag. Nach zehn Jahren ist es kein Thema mehr, wie beim Ruf.</summary>
    private void HoertEsAnders(int wer) { for (int i = _gehoert.Count - 1; i >= 0; i--) { var g = _gehoert[i]; if (g.Wer != wer) continue; if (Tag - g.Am > D.Ruf.Jahre * 365 || !Lebt(g.Zu)) { _gehoert.RemoveAt(i); continue; } if (g.Anders.FirstOrDefault(w => Lebt(w) && Nahe(w, wer) && Vertrauen(wer, w) > (Lebt(g.Von) ? Vertrauen(wer, g.Von) : D.Berg.Grundwert)) != 0) NimmtZurueck(i); } }

    // ---- Wen man dort trifft (P87) ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer auf dem Zeltplatz wohnt. Steht auch in Thema 6, hier nur, um nicht alle zu fragen.</summary>
    private readonly SortedSet<int> _camper = new();

    /// <summary>Alle Teams, die zur selben Zeit am selben Ziel waren. Wer zuerst heimfährt, bei dem wird gerechnet, so kommt jedes Paar genau einmal dran.</summary>
    private void Nachbarn(Fahrt f, int[] da)
    {
        foreach (var g in K.Zeit.WerIstAm(f.Ziel))
        {
            if (g.Nr == f.Nr) continue;
            int abende = K.Heute.DayNumber - Math.Max(f.BergAb.DayNumber, g.BergAb.DayNumber);
            if (abende <= 0) continue;
            foreach (int a in da) foreach (int b in g.Leute) if (a != b && Lebt(b)) Abends(a, b, abende, Kennenlernort.Huette);
        }
        if (f.Art == Fahrtart.Expedition || _camper.Count == 0) return;
        foreach (int c in _camper.ToArray())
        {
            if (!Lebt(c)) { _camper.Remove(c); continue; }
            if (f.Leute.Contains(c) || K.Fahrten.Lage(c) != Lebenslage.Zuhause || !K.Zeit.IstHausberg(c, f.Ziel)) continue;
            foreach (int a in da) Abends(a, c, D.Abende.Zeltplatz, Kennenlernort.Huette);
        }
    }

    /// <summary>
    /// Ein paar Abende am selben Ort. Wer höchstens 250 km auseinander wohnt, kommt sich doppelt so schnell näher (P73, Anfrage 23). Vertrauen ändert sich dabei nicht, das gibt es nur am Berg.
    /// </summary>
    private void Abends(int a, int b, double abende, Kennenlernort wo)
    {
        bool kannte = Kennt(a, b); LerntKennen(a, b, wo);
        if (K.Zeit.WohnenNah(a, b)) abende *= D.Abende.NahMal;
        var w = D.Passen(Zuege(a), Zuege(b), Wer(a).Schwerpunkt == Wer(b).Schwerpunkt);
        foreach (var (x, y) in new[] { (a, b), (b, a) })
        {
            var k = Trage(x, y); double s = Heute(x, k), neu = Math.Round(D.NachAbenden(w, s, abende), 2); if (neu > s && (Wesen(x) & Entscheiden.Wesen.Verschlossen) != 0) neu = Math.Round(D.NachAbenden(w, s, abende / D.VerschlossenMal), 2);
            if (neu != s) (k.Sympathie, k.Am, k.Vertrauen) = (neu, Tag, D.Berg.Gedeckelt(k.Vertrauen, neu));
        }
        Pruefe(a, b); if (kannte) TrifftWieder(a, b, wo);
    }

    private int GartentageImJahr(int wer) => K.Leute.KannKlettern(wer) ? D.Abende.Garten[(int)K.Planung.Bedeutung(wer)] : 0;

    /// <summary>An jedem Tag im Klettergarten mit 5 % jemanden, der höchstens 250 km entfernt wohnt und ungefähr gleich gut ist. Die anderen lernen sich einmal im Jahr zusammengerechnet kennen.</summary>
    private void ImKlettergarten(int wer, int tage)
    {
        int mal = 0; for (int i = 0; i < tage; i++) if (Wuerfel.Random() < D.Klettergarten.Chance) mal++;
        if (mal == 0) return;
        double Beste(int w) => Enum.GetValues<Faehigkeit>().Max(f => K.Leute.MitAlter(w, f)); double beste = Beste(wer);
        var nah = InDerGegend(wer).Where(w => w != wer && Math.Abs(Beste(w) - beste) <= D.Klettergarten.Koennen && K.Leute.KannKlettern(w)).ToArray();
        for (int i = 0; i < mal && nah.Length > 0; i++) Abends(wer, Wuerfel.Choice(nah), 1 / D.Abende.NahMal, Kennenlernort.Klettergarten);     // die 5 % gelten schon für Leute aus der Gegend
    }

    // Wer wo wohnt, damit niemand alle durchgehen muss
    private readonly Dictionary<string, SortedSet<int>> _amOrt = new(StringComparer.Ordinal);
    private void ZumOrt(int wer) { string o = Wer(wer).Heimat; if (!_amOrt.TryGetValue(o, out var l)) _amOrt[o] = l = new(); l.Add(wer); }
    private void VomOrt(int wer, string ort) { if (_amOrt.TryGetValue(ort, out var l)) l.Remove(wer); }
    private IEnumerable<int> InDerGegend(int wer)
    {
        foreach (string o in Leuteregeln.Orte.Nahe(Wer(wer).Heimat)) if (_amOrt.TryGetValue(o, out var l)) foreach (int w in l) yield return w;
    }

    // ---- Der Tag des Spielers -----------------------------------------------------------------------------------------------------------------------------------

    private void MerkeSpielertag() { if (K.SpielerLebt) Merke(K.Heute.AddDays(1), "beziehungen/tag", K.Spieler); }

    /// <summary>Steht heute Klettergarten im Wochenplan und er ist zuhause, trifft er vielleicht jemanden.</summary>
    private void TagDesSpielers()
    {
        if (!K.SpielerLebt || K.Lage != Lebenslage.Zuhause) return;
        int ich = K.Spieler;
        var plan = K.Kalender.Am(K.Heute);
        if ((plan.Erste.Was == "klettergarten" || plan.Zweite?.Was == "klettergarten") && K.Leute.KannKlettern(ich) && !K.Geld.Arbeitet(ich, K.Heute)) ImKlettergarten(ich, 1);
        TagPrivat(ich);
    }
}
