using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Stil, Größe, Hochträger, Flaschen und Posten im Basislager (P241 bis P243, P163 bis P165)
public sealed partial class Expeditionsthema
{
    private void VerbindeAufstellung()
    {
        Auf<FahrtGeplant>(m => { if (m.Fahrt.Art == Fahrtart.Expedition && !_exp.ContainsKey(m.Fahrt.Nr) && m.Fahrt.Stand != Fahrtstand.Geplatzt && !_stelltFirma) Uebliche(m.Fahrt); });
        Auf<KommtDazu>(m => { if (!_exp.TryGetValue(m.Fahrt.Nr, out var x)) return; if (!x.Abgemacht.ContainsKey(m.Wer)) x.Abgemacht[m.Wer] = Ueblich(m.Fahrt, x, m.Wer); if (m.Fahrt.Art == Fahrtart.Expedition && m.Fahrt.Stand == Fahrtstand.Geplant) x.Plan = x.Plan with { Flaschen = FlaschenFuer(m.Fahrt, x.Plan) }; });
        Auf<NichtDabei>(m => { if (!_exp.TryGetValue(m.Fahrt.Nr, out var x)) return; x.Abgemacht.Remove(m.Wer); if (m.Fahrt.Art == Fahrtart.Expedition && m.Fahrt.Stand == Fahrtstand.Geplant) x.Plan = x.Plan with { Flaschen = FlaschenFuer(m.Fahrt, x.Plan) }; });
        Faellig("expeditionen/platz", v => PlatzFrei((int)v.Zahl));
        Auf<FahrtGeplatzt>(m => { VereinsfahrtVorbei(m.Fahrt, m.Grund); _exp.Remove(m.Fahrt.Nr); });
        Auf<AmBergVerletzt>(m => { if (K.Fahrten.Laufende(m.Wer) is { } f && _exp.TryGetValue(f.Nr, out var x)) x.Verletzt[m.Wer] = Math.Max(x.Verletzt.GetValueOrDefault(m.Wer), (int)m.Stufe); });
        Auf<Gestorben>(m => { foreach (var x in _exp.Values) x.Unten.RemoveAll(u => u.Wer == m.Wer); });
        // Wer nur als Partner mitgekommen wäre, bleibt nach der Trennung zuhause (REDWM 31)
        Auf<PartnerWeg>(m => { foreach (int nr in m.Fahrten) if (_exp.TryGetValue(nr, out var x) && x.Organisator != m.Partner) x.Unten.RemoveAll(u => u.Wer == m.Partner); });
        Auf<VomBergZurueck>(m => { if (_exp.TryGetValue(m.Fahrt.Nr, out var x)) NachDemBerg(m.Fahrt, x, m.Ergebnis); });
        Auf<FahrtVorbei>(m => _exp.Remove(m.Fahrt.Nr));
    }

    /// <summary>Leitet er gerade eine Expedition oder bereitet er eine vor?</summary>
    public bool Organisiert(int wer) => _exp.Values.Any(x => x.Organisator == wer) || K.Fahrten.Von(wer).Any(f => f.Art == Fahrtart.Expedition && f.Leiter == wer);

    // ---- Fragen --------------------------------------------------------------------------------------------------------------------------------------

    public Aufstellung? Von(int fahrtNr) => _exp.GetValueOrDefault(fahrtNr)?.Plan;
    public Absprache? Abgemacht(int fahrtNr, int wer) => _exp.TryGetValue(fahrtNr, out var x) && x.Abgemacht.TryGetValue(wer, out var a) ? a : null;
    public IReadOnlyList<(int Wer, Aufgabe Posten)> ImBasislager(int fahrtNr) => _exp.TryGetValue(fahrtNr, out var x) ? x.Unten.ToArray() : Array.Empty<(int, Aufgabe)>();

    /// <summary>Mit welcher Art dieser Berg zuletzt geschafft wurde, je Ziel. Gemerkt wird nur, was in dieser Welt geschah.</summary>
    private readonly SortedDictionary<string, Expeditionsart> _zuletzt = new(StringComparer.Ordinal);
    /// <summary>
    /// Wer keine Art besonders mag, nimmt die, mit der der Berg oder ein gleich hoher zuletzt geschafft wurde (P243). ANNAHME: War in dieser Welt noch niemand so hoch, gilt ab 8.000 m die Belagerung und darunter unterstützt, wie es vor 1963 üblich war.
    /// </summary>
    private Expeditionsart ZuletztSo(string ziel)
    {
        if (_zuletzt.TryGetValue(ziel, out var a)) return a; double h = K.Regeln.Berge[ziel].Hoehe; (double Weit, string Berg) best = (double.MaxValue, ""); foreach (string b in _zuletzt.Keys) if (Math.Abs(K.Regeln.Berge[b].Hoehe - h) is var weit && weit <= R.HochWie && weit < best.Weit) best = (weit, b); return best.Berg.Length > 0 ? _zuletzt[best.Berg] : h >= 8000 ? Expeditionsart.Belagerung : Expeditionsart.Unterstuetzt;
    }

    private bool GibtHochtraeger(string ziel) => Welt.Weltjahr.Hochtraegerregion(ziel, K.Kern.Hochtraegerregeln.LandAm(ziel)) is not null;
    private static readonly Expeditionsart[] Kleiner = { Expeditionsart.Belagerung, Expeditionsart.Unterstuetzt, Expeditionsart.Selbststaendig, Expeditionsart.Alpinstil };

    /// <summary>Welche Arten er sich an diesem Berg vorstellen kann, die liebste zuerst (P243, Schritt 1). Können und Geld sind dabei noch nicht geprüft.</summary>
    private IEnumerable<Expeditionsart> Arten(int leiter, string ziel)
    {
        double h = K.Regeln.Berge[ziel].Hoehe; bool traeger = GibtHochtraeger(ziel); var l = new List<Expeditionsart>(); if (Ist(leiter, "mag alpinstil")) l.Add(Expeditionsart.Alpinstil); if (Ist(leiter, "mag belagerung")) l.Add(Expeditionsart.Belagerung); int ab = Array.IndexOf(Kleiner, ZuletztSo(ziel)); for (int i = Math.Max(0, ab); i < Kleiner.Length; i++) l.Add(Kleiner[i]);
        double fuehrung = K.Leute.Koennen(leiter, Faehigkeit.Fuehrung);
        foreach (var a in l.Distinct())
        {
            if (a is Expeditionsart.Belagerung or Expeditionsart.Unterstuetzt && !traeger || a == Expeditionsart.Belagerung && h < 8000) continue; if (fuehrung < P.NoetigeFuehrung(true, a == Expeditionsart.Belagerung, Wesen(leiter))) continue;
            if (a == Expeditionsart.Alpinstil && h >= 7000 && !K.Beziehungen.HaeltFuerMoeglich(leiter, leiter, Wagnis.Alpinstil, h)) continue; yield return a;
        }
    }

    public Aufstellung? WieGehtEr(int leiter, string ziel, DateOnly ab, int tage, double jeKopf)
    {
        foreach (var a in Arten(leiter, ziel)) { var plan = Stelle(a, leiter, ziel, ab); if (plan is not null && K.Geld.Kosten(leiter, ziel, Fahrtart.Expedition, plan.Kletterer, ab, tage, plan).Summe / (double)plan.Kletterer <= jeKopf) return plan; } return null;
    }

    public Aufstellung? Stelle(Expeditionsart art, int leiter, string ziel, DateOnly ab, int kletterer = 0)
    {
        double h = K.Regeln.Berge[ziel].Hoehe; bool traeger = GibtHochtraeger(ziel) && !(K.Zeit.Sicherheit(ziel, ab) == Unsicherheit.Krieg && Fest("krieg", K.Regeln.Berge[ziel].Gebiet, new DateOnly(ab.Year, 1, 1)) < R.KriegOhneTraeger); if (art is Expeditionsart.Belagerung or Expeditionsart.Unterstuetzt && !traeger) return null; var (von, bis, _, htBis) = R.Grenzen(art); int k, braucht, ht = 0, posten = 0;
        switch (art)
        {
            case Expeditionsart.Belagerung:
                (braucht, ht, _) = R.Bedarf(h, art); k = Math.Min(bis, braucht + R.Reserve(braucht, Ist(leiter, "waghalsig"), Ist(leiter, "vorsichtig"))); posten = R.Posten; break;
            case Expeditionsart.Unterstuetzt: braucht = von; k = R.UnterstuetztLeute; break;
            case Expeditionsart.Alpinstil: k = braucht = von; break;
            case Expeditionsart.Selbststaendig: (braucht, _, _) = R.Bedarf(h, art); k = braucht; break;
            default: k = braucht = 1; break;
        }
        if (kletterer > 0) k = Math.Clamp(kletterer, von, bis); if (art == Expeditionsart.Unterstuetzt) ht = Math.Max(1, R.HochtraegerFuer(h, k, htBis));
        // Flaschen nach Berg, Jahr und Ansicht (EICHEN-N Punkt 9). Wer mitkommt, steht hier noch nicht fest, also entscheidet der Leiter. Ohne Hochträger trägt sie niemand
        bool flaschen = art is Expeditionsart.Belagerung or Expeditionsart.Unterstuetzt && NimmtFlaschen(leiter, new[] { leiter }, ziel);
        return new Aufstellung(art, k, braucht, posten, Bekommt(ziel, Spielkern.Hochtraegerwunsch(ht), ab, 0), flaschen ? R.Flaschen(Math.Min(k, R.GipfelplaetzeBelagerung)) : 0);
    }

    public bool NimmtFlaschen(int leiter, IReadOnlyCollection<int> leute, string ziel) => WerOhneGeht(leiter, leute, ziel).Count < leute.Count;
    public IReadOnlyList<int> WerOhneGeht(int leiter, IReadOnlyCollection<int> leute, string ziel, bool? spieler = null, IReadOnlyCollection<int>? muessen = null)
    {
        double h = K.Regeln.Berge[ziel].Hoehe; var w = K.Kern.Flaschenwahl; var da = leute.Where(n => K.Bestand.Finde(n) is not null).ToArray(); if (!w.Fraglich(h)) return spieler == false ? leute.Where(n => n != K.Spieler).ToArray() : leute.ToArray(); bool chef = spieler is not null && leiter == K.Spieler;
        var er = Mensch(leiter);
        // Was einer will, sagt die Planung, dieselbe Frage wie zuhause. Den Spieler überredet keiner, und leitet er selbst, sagt er den anderen nur, was er will
        return w.Ohne(er, da.Select(Mensch).ToArray(), h, _ => true, p => p.Nummer == K.Spieler && spieler is { } s ? s : K.Planung.WasDenktEr(p.Nummer, Kopfblock.OhneFlasche, h, leiter) == Ansicht.WillEs,
            p => muessen?.Contains(p.Nummer) == true ? Flaschenwort.RedetEsAus : chef ? Flaschenwort.Laesst : ZuFlasche(leiter, p.Nummer, ziel) is var wort && p.Nummer == K.Spieler && spieler is not null && wort == Flaschenwort.RedetEsAus ? Flaschenwort.Laesst : wort);
    }
    public Flaschenwort ZuFlasche(int leiter, int wer, string ziel) { double h = K.Regeln.Berge[ziel].Hoehe; return K.Kern.Flaschenwahl.Wort(Mensch(leiter), Mensch(wer), h, K.Beziehungen.HaeltFuerMoeglich(leiter, leiter, Wagnis.OhneFlasche, h)); }
    private Entscheiden.Person Mensch(int n) => new(Enumerable.Range(0, Begriffe.AnzahlFaehigkeiten).Select(f => (double)K.Leute.Koennen(n, (Faehigkeit)f)).ToArray()) { Nummer = n, Wesen = Entscheiden.Wesenszuege.Von(Wer(n), K.Kern.Eigenschaften), Vertraut = o => K.Beziehungen.Vertrauen(n, o) };
    /// <summary>
    /// Gekauft werden Flaschen für die, die welche nehmen, höchstens für die Plätze im Gipfelteam. Solange noch Leute fehlen, rechnet der Leiter bei denen so, wie er selbst geht. Ohne Hochträger trägt sie niemand.
    /// </summary>
    private int FlaschenFuer(Fahrt f, Aufstellung plan)
    {
        if (plan.HochtraegerZahl <= 0 || f.Leute.Count == 0) return 0; var ohne = WerOhneGeht(f.Leiter, f.Leute, f.Ziel); int mit = f.Leute.Count - ohne.Count, fehlen = Math.Max(0, plan.Kletterer - f.Leute.Count); if (!ohne.Contains(f.Leiter)) mit += fehlen; return mit <= 0 || !K.Kern.Flaschenwahl.Fraglich(K.Regeln.Berge[f.Ziel].Hoehe) ? 0 : R.Flaschen(Math.Min(mit, R.GipfelplaetzeBelagerung));
    }

    /// <summary>Wen man noch bekommt. Die Guten sind knapp, wer spät fragt, bekommt nur Einfache und Solide (P164).</summary>
    private int[] Bekommt(string ziel, int[] wunsch, DateOnly ab, int ausser)
    {
        if (wunsch.Sum() == 0 || R.HochtraegerDa(ziel, K.Kern.Hochtraegerregeln.LandAm(ziel), ab.Year) is not { } da) return wunsch; int gut = 0, spitze = 0; foreach (var x in _exp.Values) if (x.Nr != ausser && x.Plan.HochtraegerZahl > 0 && K.Fahrten.Finde(x.Nr) is { } f && f.Abreise.Year == ab.Year && Math.Abs(f.Abreise.Month - ab.Month) <= 2 && R.HochtraegerDa(f.Ziel, K.Kern.Hochtraegerregeln.LandAm(f.Ziel), ab.Year)?.Region == da.Region) { gut += x.Plan.Hochtraeger[2]; spitze += x.Plan.Hochtraeger[3]; } return Hochtraegerregeln.Bekommt(da, wunsch, (gut, spitze));
    }

    // ---- Eine Fahrt wird aufgestellt --------------------------------------------------------------------------------------------------------------------

    public Aufstellung? Ueblich(int leute) => new(leute == 1 ? Expeditionsart.Allein : Expeditionsart.Selbststaendig, leute, Math.Min(leute, 2), 0, new int[4], 0);
    /// <summary>Niemand hat gesagt, wie sie gehen. Dann nehmen sie die Art, die zu ihrer Zahl passt, ohne Hochträger, wenn der Leiter keine bezahlt hat.</summary>
    private void Uebliche(Fahrt f)
    {
        int n = f.Leute.Count; var start = K.Leute.Startexpedition(f.Nr); int ht = start?.Hochtraeger ?? 0; var art = ht >= R.Grenzen(Expeditionsart.Belagerung).HtVon ? Expeditionsart.Belagerung : ht > 0 ? Expeditionsart.Unterstuetzt : n == 1 ? Expeditionsart.Allein : Expeditionsart.Selbststaendig;
        Trage(f, new Aufstellung(art, n, Math.Min(n, 2), 0, Bekommt(f.Ziel, Spielkern.Hochtraegerwunsch(ht), f.Abreise, f.Nr), 0), null);
    }
    public void Stelle(int fahrtNr, Aufstellung plan, IReadOnlyDictionary<int, Absprache>? abgemacht = null) { if (!Firmenfahrt(fahrtNr) && Geplant(fahrtNr) is { } f && f.Art == Fahrtart.Expedition) Trage(f, plan with { Hochtraeger = Bekommt(f.Ziel, Spielkern.Hochtraegerwunsch(plan.HochtraegerZahl), f.Abreise, f.Nr) }, abgemacht); }
    private Expedition Trage(Fahrt f, Aufstellung plan, IReadOnlyDictionary<int, Absprache>? abgemacht)
    {
        if (f.Art == Fahrtart.Expedition) plan = plan with { Flaschen = FlaschenFuer(f, plan) }; var alt = _exp.GetValueOrDefault(f.Nr); if (alt is not null) plan = plan with { Tiere = plan.Tiere ?? alt.Plan.Tiere, Ruhetage = plan.Ruhetage ?? alt.Plan.Ruhetage, Wetter = plan.Wetter ?? alt.Plan.Wetter }; var x = new Expedition { Nr = f.Nr, Plan = plan, Geber = alt?.Geber ?? "", Organisator = alt?.Organisator ?? 0 }; if (alt is not null) { foreach (var (w, a) in alt.Abgemacht) x.Abgemacht[w] = a; x.Unten.AddRange(alt.Unten); x.Gefragt.UnionWith(alt.Gefragt); foreach (var (m, z) in alt.Marken) x.Marken[m] = z; } _exp[f.Nr] = x; if (abgemacht is not null) foreach (var (w, a) in abgemacht) Vereinbare(f, x, w, a);
        foreach (int w in f.Leute) if (!x.Abgemacht.ContainsKey(w)) x.Abgemacht[w] = Ueblich(f, x, w); if (f.Art != Fahrtart.Expedition) return x; VersprichPlaetze(f, x); if (x.Plan.Posten > 0 || x.Organisator > 0) BesetzePosten(f, x); FristenFuer(f, x); if (f.Leute.Count < plan.Kletterer && !x.Marken.ContainsKey("fuersprache")) { x.Marken["fuersprache"] = 1; Merke(K.Heute.AddDays(1), "expeditionen/platz", 0, f.Nr); } return x;
    }
    private void Vereinbare(Fahrt f, Expedition x, int wer, Absprache a) { x.Abgemacht[wer] = a; K.Geld.SetzeBeitrag(f.Nr, wer, a.Geld, a.Betrag); Melde(new Ausgemacht(f.Nr, wer, a)); }

    /// <summary>Das Team ist nicht voll. Wer dabei ist oder den Leiter kennt, schlägt seinen Schützling vor (P273, Anfrage 59).</summary>
    private void PlatzFrei(int nr)
    {
        if (Firmenfahrt(nr) || Geplant(nr) is not { } f || !_exp.TryGetValue(nr, out var x)) return; foreach (int m in f.Leute.Concat(K.Beziehungen.Bekannte(f.Leiter)).Distinct().Order().ToArray()) if (m != K.Spieler && K.Bestand.Lebt(m)) foreach (int s in K.Beziehungen.Schuetzlinge(m)) { if (f.Leute.Count >= x.Plan.Kletterer) return; K.Beziehungen.LegtWortEin(m, s, nr); }
    }

    // ---- Posten im Basislager (P243, Anfrage 59) ----------------------------------------------------------------------------------------------------------

    /// <summary>Welcher Posten zu ihm passt: Arzt nur, wer es ist, am Fernglas, wer Gefahren am besten sieht, sonst am Funk.</summary>
    private Aufgabe? FreierPosten(Expedition x, int wer)
    {
        if (x.Plan.Posten <= x.Unten.Count) return null; bool Frei(Aufgabe a) => x.Unten.All(u => u.Posten != a); string beruf = K.Geld.Beruf(wer); if (beruf == Geld.Berufe.Arzt && Frei(Aufgabe.Arzt)) return Aufgabe.Arzt; if (beruf == Geld.Berufe.Kamera && Frei(Aufgabe.Kamera)) return Aufgabe.Kamera; return Frei(Aufgabe.Funk) ? Aufgabe.Funk : Frei(Aufgabe.Beobachter) ? Aufgabe.Beobachter : null;
    }
    public Aufgabe? PostenFuer(int fahrtNr, int wer) => Geplant(fahrtNr) is not { } f || !_exp.TryGetValue(fahrtNr, out var x) || f.Leute.Contains(wer) || x.Unten.Any(u => u.Wer == wer) || !K.Bestand.Lebt(wer) || !K.Fahrten.Frei(wer, f.Abreise, f.Rueckkehr) ? null : FreierPosten(x, wer);
    public bool GibPosten(int fahrtNr, int wer) { if (PostenFuer(fahrtNr, wer) is not { } a) return false; _exp[fahrtNr].Unten.Add((wer, a)); return true; }
    /// <summary>
    /// Den Funk macht der Leiter, wenn er nicht klettert. Auf die anderen Posten kommt, wer Zeit hat und selbst keine Touren plant: ein freier Organisator aus seinem Land oder ein Gast mit Geld.
    /// ANNAHME: Findet sich niemand, bleibt der Posten offen, dann springt ein Kletterer ein, der gerade ausruht, wie im Konzept.
    /// </summary>
    private void BesetzePosten(Fahrt f, Expedition x)
    {
        if (x.Organisator is > 0 and var chef && !f.Leute.Contains(chef) && K.Bestand.Lebt(chef) && x.Unten.All(u => u.Wer != chef)) x.Unten.Add((chef, Aufgabe.Funk));
        foreach (int w in K.Beziehungen.Bekannte(f.Leiter)) { if (x.Unten.Count >= x.Plan.Posten) break; if (w != K.Spieler && K.Leute.Rolle(w) is Leuterolle.Organisator or Leuterolle.Gast && !f.Leute.Contains(w) && !_exp.Values.Any(y => y.Unten.Any(u => u.Wer == w)) && K.Beziehungen.Vertrauen(w, f.Leiter) >= P.VertrauenAb) GibPosten(f.Nr, w); }
    }
}
