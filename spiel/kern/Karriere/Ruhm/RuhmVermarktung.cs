using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere.Geld;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Was jemand nach der Tour aus ihr macht: Interviews, Vorträge, Buch und Film (P191, P253, P254, P293, P294). Alle anderen entscheiden das nach ihrem Charakter, der Spieler bucht selbst
public sealed partial class Ruhmthema
{
    /// <summary>Etwas, woran gerade jemand arbeitet. Tage sind schon getan, beim Spieler Tag für Tag, bei allen anderen steht fest, wann es fertig ist.</summary>
    private sealed class Arbeit { public long Nr; public int Wer, Fahrt, Vertrag, Trotzdem, Verdient; public Vermarktung Was; public double Tage; public DateOnly Seit, Bis; }
    private sealed class Lesereise { public int Wer, Fahrt, Soll; public double Gemacht; public DateOnly Bis; public bool Film; public long Termin; }

    private readonly SortedDictionary<long, Arbeit> _arbeit = new(); private long _naechsteArbeit = 1;
    private readonly List<Buchangabe> _buecher = new(); private readonly List<Lesereise> _lesungen = new();
    /// <summary>Touren, über die es etwas zu erzählen gibt: an welcher Stelle im Tourenbuch sie stehen.</summary>
    private readonly SortedDictionary<int, int> _stoff = new();
    /// <summary>Wessen Geschichte schon vor der Tour verkauft war, solange sie noch läuft.</summary>
    private readonly SortedDictionary<int, int> _vorab = new();
    private readonly SortedDictionary<int, (int Jahr, int Zahl, int Monat, int ImMonat)> _abende = new();
    private Marktregeln V = null!;

    private void VerbindeVermarktung()
    {
        V = Marktregeln.Von(K.Regeln, K.Kern.Anlage);
        Auf<VertragGeschlossen>(m => { if (m.FahrtNr > 0 && m.Geber is Geberart.Verlag or Geberart.Sender && K.Fahrten.Finde(m.FahrtNr) is not null) _vorab[m.FahrtNr] = m.Wer; });
        Auf<FahrtGeplatzt>(m => _vorab.Remove(m.Fahrt.Nr));
        Auf<ImBasislager>(SchriebImLager); Auf<FahrtVorbei>(m => { SchriebUnterwegs(m.Fahrt); if (_stoff.ContainsKey(m.Fahrt.Nr)) foreach (int w in m.Fahrt.Leute) if (K.Bestand.Lebt(w)) Merke(K.Heute.AddDays(1), "ruhm/markt", w, m.Fahrt.Nr); if (_vorab.Remove(m.Fahrt.Nr, out int wer) && !K.Bestand.Lebt(wer) && _stoff.ContainsKey(m.Fahrt.Nr)) Vererbe(wer, m.Fahrt.Nr); });
        Faellig("ruhm/markt", v => UeberlegtSich(v.Wer, (int)v.Zahl, v.Angabe.Length > 0));
        Faellig("ruhm/arbeit", v => { if (_arbeit.TryGetValue(v.Zahl, out var a)) Kommtdran(a); });
        Faellig("ruhm/lesungen", v => LesungenVorbei((int)v.Zahl, v.Angabe == "film"));
        Auf<Gestorben>(m => { foreach (var a in _arbeit.Values.Where(a => a.Wer == m.Wer).ToArray()) { _arbeit.Remove(a.Nr); if (a.Was == Vermarktung.Buch) Vererbe(a.Wer, a.Fahrt); } _abende.Remove(m.Wer); _lesungen.RemoveAll(l => l.Wer == m.Wer); });
        Auf<JahrBeginnt>(_ => Werbung());
        K.Fragen.BeiAntwort("ruhm/vermarkten", (f, wahl) => NimmtSichVor((int)f.Zahl, f.Angabe, wahl));
        K.Fragen.BeiAntwort("ruhm/trotzdem", (f, wahl) => { if (wahl == 1) FrageSpieler((int)f.Zahl, true); });
        K.Fragen.BeiAntwort("ruhm/erbe", (f, wahl) => { if (wahl == 0) Beginne(K.Spieler, (int)f.Zahl, Vermarktung.Buch, 0, 0); });
        K.Fragen.BeiAntwort("ruhm/werbung", (f, wahl) => { if (wahl == 0 && K.SpielerLebt) K.Geld.Bekomme(K.Spieler, (int)f.Zahl, Einnahme.Werbung); });
        // Was der Spieler dafür in seinen Kalender legt
        K.Kalender.Biete("interviews", t => Tut(t, Vermarktung.Interviews)); K.Kalender.Biete("vortrag", t => Vortrag(t.Wer, Stelle(t))); K.Kalender.Biete("schreiben", t => Tut(t, Vermarktung.Buch));
        K.Kalender.Biete("lesung", t => Lesung(t.Wer, t.Anteil)); K.Kalender.Biete("firma", t => K.Geld.FuerDieFirma(t.Wer, t.Anteil));
    }
    private static int Stelle(Tagesanteil t) => int.TryParse(t.Angabe, out int n) ? n : 0;

    // ---- Was eine Geschichte wert ist (P143) -----------------------------------------------------------------------------------------------------------

    private Toureintrag? Stoff(int fahrt) => _stoff.TryGetValue(fahrt, out int i) ? _touren[i] : null;
    private IEnumerable<Tat> Davon(int wer, int fahrt) => _name.Finde(wer)?.Taten.Where(t => t.Fahrt == fahrt && fahrt > 0) ?? Enumerable.Empty<Tat>();
    /// <summary>Rekord und Drama zählen wie beim Ruhm, mit seinem Anteil im Team. Ein Gipfel ohne beides zählt den halben Berg.</summary>
    private double Punkte(int wer, int fahrt) => Davon(wer, fahrt).Sum(t => t.Basis) is > 0 and var p ? p : Stoff(fahrt) is { } t && t.Oben.Contains(wer) ? V.G.Geschichte(V.G.Bergwert(t.Ziel), 0, false, true) : 0;
    private bool HatRekord(int wer, int fahrt) => Davon(wer, fahrt).Any(t => t.Basis > 0);
    private bool Gemacht(int wer, int fahrt, Vermarktung was) => Davon(wer, fahrt).Any(t => (t.Gemacht & 1 << (int)was) != 0) || _arbeit.Values.Any(a => a.Wer == wer && a.Fahrt == fahrt && a.Was == was);
    private double Erzaehlwert(int wer, int fahrt) => V.G.WertDerTour(Ruhm(wer), fahrt == 0 ? 0 : Punkte(wer, fahrt));
    /// <summary>Das zweite Buch über dieselbe Tour bringt nur die Hälfte, egal wer aus dem Team das erste schrieb. Beim Film zählt auch, wie weit gefilmt wurde.</summary>
    private double MalWert(int fahrt, bool film) => (_buecher.Any(b => b.FahrtNr == fahrt && b.Film == film) ? V.ZweitesBuch : 1) * (film && Stoff(fahrt) is { } t ? V.G.Filmanteil(t.Oben.Count > 0, true, HatKamera(t)) : 1);
    private bool HatKamera(Toureintrag t) => t.Oben.Concat(t.Dabei).Any(w => K.Bestand.Finde(w) is not null && K.Bestand.Lebt(w) && K.Geld.Beruf(w) == Berufe.Kamera);
    private bool Gefilmt(Toureintrag t) => t.Tag.Year >= V.SelbstFilmenAb || HatKamera(t);

    /// <summary>Nach dem Eintrag im Tourenbuch: Gibt es über diese Tour etwas zu erzählen?</summary>
    private void MerkeStoff(Fahrt f, int stelle) { if (_vorab.ContainsKey(f.Nr) || f.Leute.Any(w => K.Bestand.Lebt(w) && (HatRekord(w, f.Nr) || Ruhm(w) >= V.BezahltAb && _touren[stelle].Oben.Contains(w)))) _stoff[f.Nr] = stelle; }

    // ---- Wer was macht (P253, P293) --------------------------------------------------------------------------------------------------------------------

    /// <summary>0 nichts, 1 Interviews, 2 dazu Vorträge und ein Buch, 3 alles, was man ihm anbietet.</summary>
    private int Machart(int wer)
    {
        var z = Zuege(wer); if (V.Nie(z)) return 0;
        return V.Art(z, LebtVomKlettern(wer) || K.Planung.Lebenstraum(wer)?.Nr == V.DavonLeben || K.Planung.Ziele(wer).Any(v => v.Nr == V.DavonLeben));
    }
    /// <summary>Was ein bekannter Name von allein bringt: Werbung und Vorträge ohne neue Geschichte. Der Spieler bucht beides selbst, und wer im Staatskader ist, darf es nicht.</summary>
    public double NameImMonat(int wer)
    {
        if (wer == K.Spieler || Ruhm(wer) is var r && r < V.BezahltAb || K.Geld.Beruf(wer) == Berufe.Staat) return 0;
        // ANNAHME: Wer mit einem Teil davon nichts anfangen kann, macht keine Werbung, auch wenn ihm Geld für sein Ziel fehlt
        return ((V.MagNicht.Any(Zuege(wer).Contains) ? 0 : V.WerbungJeRuhm * r) + (Machart(wer) >= 2 ? V.AbendeImJahr * V.G.Vortragshonorar(V.G.WertDerTour(r, 0)) : 0)) / 12;
    }

    /// <summary>Zuhause überlegt er, was er aus der Tour macht. Was erst später erlaubt ist, überlegt er sich nach einem Jahr.</summary>
    private void UeberlegtSich(int wer, int fahrt, bool spaeter)
    {
        if (!K.Bestand.Lebt(wer) || Stoff(fahrt) is not { } t) return;
        // Was schon verkauft ist, muss er liefern, egal wie er ist
        if (!spaeter) foreach (var m in K.Geld.Medienvertraege(wer).Where(m => m.FahrtNr == fahrt)) Beginne(wer, fahrt, m.Was switch { Medium.Buch => Vermarktung.Buch, Medium.Film => Vermarktung.Film, _ => Vermarktung.Interviews }, m.Nr, 0);
        if (wer == K.Spieler) { FrageSpieler(fahrt, false, spaeter); return; }
        int art = Machart(wer); if (art == 0 && !V.Nie(Zuege(wer)) && BrauchtGeld(wer)) art = 1; if (art == 0) return; bool wartet = false, rekord = HatRekord(wer, fahrt); bool? trotzdem = null;
        int frei = (K.Fahrten.Naechste(wer)?.Abreise.DayNumber ?? K.Heute.DayNumber + 365) - K.Heute.DayNumber;
        foreach (var was in Enum.GetValues<Vermarktung>())
        {
            if (Gemacht(wer, fahrt, was)) continue;
            bool will = was switch
            {
                Vermarktung.Interviews => frei >= V.InterviewTage, Vermarktung.Vortraege => art >= 2 && Abendefrei(wer, frei) >= V.ReiseAb, Vermarktung.Buch => art >= 2 && rekord && !_arbeit.Values.Any(a => a.Wer == wer && a.Was == Vermarktung.Buch) && K.Geld.BietetDanach(wer, Punkte(wer, fahrt), Medium.Buch, MalWert(fahrt, false)) is { } b && b.Erwartet >= V.BuchAbWert,
                _ => art >= 3 && Gefilmt(t) && K.Geld.BietetDanach(wer, Punkte(wer, fahrt), Medium.Film, MalWert(fahrt, true)) is not null,
            };
            if (!will) continue; int gegen = 0;
            if (!K.Geld.DarfVermarkten(wer, fahrt, was)) { if (K.Geld.Rechte(fahrt) == Rechtestufe.ErstDerLeiter) { wartet = true; continue; } if (!(trotzdem ??= Traut(wer, t))) continue; gegen = 1; }
            Beginne(wer, fahrt, was, 0, gegen);
        }
        if (wartet && !spaeter) Merke(K.Heute.AddYears(1).AddDays(1), "ruhm/markt", wer, fahrt, "spaeter");
    }
    private bool BrauchtGeld(int wer) => K.Geld.Haushalt(wer).Schulden || K.Geld.Ueberschuss(wer) < 0;
    private bool Traut(int wer, Toureintrag t) => K.Bestand.Lebt(t.Leiter) && K.Geld.VeroeffentlichtTrotzdem(wer, t.Leiter, K.Planung.Lebenstraum(wer)?.Berg == t.Ziel, t.Oben.Contains(wer) || t.Drama);
    private int AbendeUebrig(int wer) => V.AbendeImJahr - (_abende.TryGetValue(wer, out var a) && a.Jahr == K.Heute.Year ? a.Zahl : 0);
    /// <summary>So viele Abende passen vor die nächste Fahrt, wenn er nach der Heimkehr zwei Wochen Pause macht.</summary>
    private int Abendefrei(int wer, int frei) => Math.Min(AbendeUebrig(wer), Math.Max(0, frei - 14) * V.AbendeImMonat / 30);

    // ---- Die Arbeit ------------------------------------------------------------------------------------------------------------------------------------

    private bool Beginne(int wer, int fahrt, Vermarktung was, int vertrag, int gegen)
    {
        if (Gemacht(wer, fahrt, was)) return false; bool film = was == Vermarktung.Film;
        if (vertrag == 0 && was is Vermarktung.Buch or Vermarktung.Film && (vertrag = K.Geld.VerkaufeDanach(wer, fahrt, Punkte(wer, fahrt), film ? Medium.Film : Medium.Buch, MalWert(fahrt, film))) == 0) return false;
        bool ich = wer == K.Spieler; var a = new Arbeit { Nr = _naechsteArbeit++, Wer = wer, Fahrt = fahrt, Was = was, Vertrag = vertrag, Trotzdem = gegen, Seit = K.Heute };
        // Vorträge der anderen: so viele, wie vor die nächste Fahrt passen. Ein Buch nach dem anderen
        if (was == Vermarktung.Vortraege && !ich) { int frei = (K.Fahrten.Naechste(wer)?.Abreise.DayNumber ?? K.Heute.DayNumber + 365) - K.Heute.DayNumber; a.Tage = Abendefrei(wer, frei); ZaehleAbende(wer, (int)a.Tage); }
        var ab = was == Vermarktung.Buch ? _arbeit.Values.Where(x => x.Wer == wer && x.Was == Vermarktung.Buch).Select(x => x.Bis).Append(K.Heute).Max() : K.Heute;
        a.Bis = film ? K.Heute.AddMonths(V.FilmMonate) : ich ? DateOnly.MaxValue : was switch { Vermarktung.Interviews => K.Heute.AddDays(14), Vermarktung.Vortraege => K.Heute.AddDays(14 + (int)Math.Ceiling(a.Tage * 30 / V.AbendeImMonat)), _ => ab.AddDays((int)Math.Ceiling(Schreibdauer(wer) * 7)) };
        _arbeit[a.Nr] = a; if (a.Bis != DateOnly.MaxValue) Merke(a.Bis, "ruhm/arbeit", wer, a.Nr); return true;
    }
    /// <summary>Wochen für ein Buch (P254): Ohne feste Stelle fünf Tage in der Woche, sonst fünf Abende und ein Tag am Wochenende.</summary>
    private double Schreibdauer(int wer) => K.Geld.Beruf(wer) is var b && Berufe.OhneDienst(b) ? V.Schreibtage / 5 : V.Schreibtage / (1 + 5 * K.Regeln.Beruf(b).Abend);

    private void Kommtdran(Arbeit a)
    {
        // Solange er unterwegs ist, bleibt es liegen
        if (a.Was != Vermarktung.Film && K.Fahrten.Laufende(a.Wer) is { } f) { a.Bis = f.Rueckkehr.AddDays(Math.Max(1, (f.Rueckkehr.DayNumber - f.Abreise.DayNumber) / 2)); if (a.Bis <= K.Heute) a.Bis = K.Heute.AddDays(1); Merke(a.Bis, "ruhm/arbeit", a.Wer, a.Nr); return; }
        Fertig(a);
    }

    private void Fertig(Arbeit a)
    {
        _arbeit.Remove(a.Nr); if (a.Wer != K.Spieler) Melde(new VermarktungFertig(a.Wer, a.Was, Insgesamt(a))); int wer = a.Wer; double wert = Erzaehlwert(wer, a.Fahrt);
        switch (a.Was)
        {
            case Vermarktung.Interviews:
                Mehr(wer, a.Fahrt, a.Was, V.Interviews);
                if (Vertrag(a) is > 0 and var exklusiv) K.Geld.MedienFertig(exklusiv, Ganz(wert * V.G.Medienanteil(Medium.Exklusivrechte))); else Bezahlt(a, Ganz(V.G.Interviewgeld(wert)), Einnahme.Presse); break;
            case Vermarktung.Vortraege:
                Mehr(wer, a.Fahrt, a.Was, V.Vortraege);
                // Was sein Name allein bringt, bekommt er schon jeden Monat. Mit der neuen Geschichte ist jeder Abend mehr wert
                if (wer != K.Spieler && Ruhm(wer) >= V.BezahltAb) Bezahlt(a, Ganz(a.Tage * V.G.Vortragshonorar(wert - V.G.WertDerTour(Ruhm(wer), 0))), Einnahme.Vortrag); else if (a.Trotzdem > 0) K.Geld.GegenDieRechte(wer, a.Fahrt, a.Verdient); break;
            default: Erscheint(a, wert); break;
        }
    }
    /// <summary>Der alte Spieler lebt ohne ihn weiter. Was er angefangen hat, macht er fertig wie jeder andere.</summary>
    internal void GibtAb()
    {
        foreach (var a in _arbeit.Values.Where(a => a.Wer == K.Spieler && a.Bis == DateOnly.MaxValue)) { a.Bis = K.Heute.AddDays(Math.Max(1, (int)Math.Ceiling(a.Was == Vermarktung.Buch ? Schreibdauer(a.Wer) * 7 * Resttage(a) / V.Schreibtage : Resttage(a) * 2))); Merke(a.Bis, "ruhm/arbeit", a.Wer, a.Nr); }
        _lesungen.Clear();
    }
    private static int Ganz(double x) => (int)Math.Round(x);
    /// <summary>Der Vertrag, wenn es ihn noch gibt. Nach Ablauf der Frist ist er weg.</summary>
    private int Vertrag(Arbeit a) => a.Vertrag > 0 && K.Geld.Medienvertraege(a.Wer).Any(m => m.Nr == a.Vertrag) ? a.Vertrag : 0;
    /// <summary>Was gegen die Absprache verdient ist, geht an den Leiter, und der ist sauer (P294).</summary>
    private void Bezahlt(Arbeit a, int betrag, Einnahme woher) { if (betrag > 0) K.Geld.Bekomme(a.Wer, betrag, woher); if (a.Trotzdem > 0) K.Geld.GegenDieRechte(a.Wer, a.Fahrt, betrag); }
    private void Mehr(int wer, int fahrt, Vermarktung was, double dazu) { foreach (var t in Davon(wer, fahrt).ToArray()) { t.Gemacht |= 1 << (int)was; if (t.Basis > 0) Vermarkte(wer, t, dazu); } }

    /// <summary>Wie gut ein Buch oder Film ankommt, wird einmal gewürfelt, fürs Geld und für den Ruhm (P143, P191).</summary>
    private void Erscheint(Arbeit a, double wert)
    {
        bool film = a.Was == Vermarktung.Film; int wer = a.Wer; double mal = V.G.Ankommen(Wuerfel.Random()), halb = _buecher.Any(b => b.FahrtNr == a.Fahrt && b.Film == film) ? V.ZweitesBuch : 1; var t = Stoff(a.Fahrt)!;
        // Ist die Frist verstrichen, sucht er einen neuen Verlag
        int nr = Vertrag(a); if (nr == 0) nr = K.Geld.VerkaufeDanach(wer, a.Fahrt, Punkte(wer, a.Fahrt), film ? Medium.Film : Medium.Buch, MalWert(a.Fahrt, film)); int geld = Ganz(wert * V.G.Medienanteil(film ? Medium.Film : Medium.Buch) * MalWert(a.Fahrt, film) * mal); int vorschuss = K.Geld.Medienvertraege(wer).FirstOrDefault(m => m.Nr == nr)?.Vorschuss ?? 0;
        Mehr(wer, a.Fahrt, a.Was, V.Ankommen(mal) * halb); if (nr > 0) K.Geld.MedienFertig(nr, geld); else geld = 0; if (a.Trotzdem > 0) K.Geld.GegenDieRechte(wer, a.Fahrt, geld);
        var buch = new Buchangabe(wer, a.Fahrt, t.Ziel, K.Heute, film, Titel(a.Fahrt, wer, t.Ziel, film), mal, geld); _buecher.Add(buch); Melde(new BuchErschienen(wer, (film ? "film|" : "buch|") + a.Fahrt));
        Melden(Newsart.Buch, Ruhmtexte.Von("karriere_ruhm.news_" + (film ? "film" : "buch") + (mal >= 3 ? "_bestseller" : ""), ("wer", NameVon(wer)), ("ziel", Bergname(t.Ziel))), t.Ziel, new[] { wer }, mal >= 3 ? Math.Max(AnsehenOderEhrung(wer), Ruhm(wer)) : AnsehenOderEhrung(wer), true);
        if (wer == K.Spieler) K.Rueckblick.Trage(Rueckblickteil.Geld, Ruhmtexte.Von((film ? "karriere_ruhm.film_da_" : "karriere_ruhm.buch_da_") + (geld <= 0 ? "ohne_geld" : mal < 1 ? "schlecht" : mal < 1.2 ? "normal" : mal < 3 ? "gut" : "bestseller"), ("ziel", Bergname(t.Ziel)), ("geld", geld)));
        // Lesungen gehören zum Vertrag (P254). Die anderen planen sie zwischen ihre Touren
        if (nr == 0) return; int soll = V.Lesungen(vorschuss); if (wer != K.Spieler) { if (Ruhm(wer) >= V.BezahltAb) K.Geld.Bekomme(wer, Ganz(soll * V.G.Vortragshonorar(Erzaehlwert(wer, a.Fahrt))), Einnahme.Vortrag); return; }
        var l = new Lesereise { Wer = wer, Fahrt = a.Fahrt, Soll = soll, Film = film, Bis = K.Heute.AddMonths(V.LesungenMonate) }; l.Termin = K.Kalender.Trage(l.Bis.AddMonths(-1), "ruhm", Ruhmtexte.Von("karriere_ruhm.termin_lesungen", ("ziel", Bergname(t.Ziel)), ("zahl", soll))); _lesungen.Add(l); Merke(l.Bis, "ruhm/lesungen", wer, a.Fahrt, film ? "film" : "buch"); Merke(l.Bis.AddMonths(-1), "ruhm/lesung_steht_an", wer, a.Fahrt, film ? "film" : "buch");
    }
    private TextRef Titel(int fahrt, int wer, string ziel, bool film) => Ruhmtexte.Von((film ? "karriere_ruhm.film_titel_" : "karriere_ruhm.buch_titel_") + (1 + (int)(Fest("titel", wer, new DateOnly(1963, 1, 1).AddDays(fahrt % 30000)) * V.TitelZahl)), ("ziel", Bergname(ziel)));

    // ---- Wer das Buch eines Toten übernimmt (P142) --------------------------------------------------------------------------------------------------------

    /// <summary>Ein Partner von der Tour kann das Buch übernehmen: der, den der Tote am liebsten mochte und der so etwas macht. Der Spieler wird gefragt.</summary>
    private void Vererbe(int tot, int fahrt)
    {
        if (Stoff(fahrt) is not { } t) return;
        var wer = t.Oben.Concat(t.Dabei).Distinct().Where(w => w != tot && K.Bestand.Lebt(w) && _name.Finde(w) is not null && !Gemacht(w, fahrt, Vermarktung.Buch) && (w == K.Spieler || Machart(w) >= 1) && K.Geld.BietetDanach(w, Punkte(w, fahrt), Medium.Buch, MalWert(fahrt, false)) is not null).OrderByDescending(w => K.Beziehungen.Kennt(w, tot) ? K.Beziehungen.Sympathie(w, tot) : 0).ThenBy(w => w).FirstOrDefault();
        if (wer == 0) return; if (wer != K.Spieler) { Beginne(wer, fahrt, Vermarktung.Buch, 0, 0); return; }
        K.Fragen.Stelle("ruhm/erbe", Ruhmtexte.Von("karriere_ruhm.erbe_frage", ("wer", NameVon(tot)), ("ziel", Bergname(t.Ziel))), new[] { Ruhmtexte.Von("karriere_ruhm.erbe_ja"), Ruhmtexte.Von("karriere_ruhm.erbe_nein") }, 0, 1, K.Heute.AddDays(30), 0, fahrt);
    }

    // ---- Der Spieler (P293, P294) -------------------------------------------------------------------------------------------------------------------------

    public IReadOnlyList<Vermarktungsweg> Vermarktungswege(int wer)
    {
        if (!K.Bestand.Lebt(wer)) return Array.Empty<Vermarktungsweg>(); var aus = new List<Vermarktungsweg>();
        foreach (int fahrt in _name.Finde(wer)?.Taten.Select(t => t.Fahrt).Where(f => f > 0 && _stoff.ContainsKey(f)).Distinct().OrderDescending() ?? Enumerable.Empty<int>())
        {
            var t = Stoff(fahrt)!; bool rekord = HatRekord(wer, fahrt); double wert = Erzaehlwert(wer, fahrt), basis = Davon(wer, fahrt).Sum(x => x.Basis);
            foreach (var was in Enum.GetValues<Vermarktung>())
            {
                if (Gemacht(wer, fahrt, was) || !rekord && Ruhm(wer) < V.BezahltAb) continue; Medienangebot? a = null;
                if (was is Vermarktung.Buch or Vermarktung.Film && (was == Vermarktung.Film && !Gefilmt(t) || (a = K.Geld.BietetDanach(wer, Punkte(wer, fahrt), was == Vermarktung.Film ? Medium.Film : Medium.Buch, MalWert(fahrt, was == Vermarktung.Film))) is null)) continue;
                var (tage, geld, dazu) = was switch
                {
                    Vermarktung.Interviews => (V.InterviewTage, Ganz(V.G.Interviewgeld(wert)), V.Interviews), Vermarktung.Vortraege => (V.ReiseAb, Ruhm(wer) >= V.BezahltAb ? Ganz(V.G.Vortragshonorar(wert)) * V.ReiseAb : 0, V.Vortraege),
                    _ => (was == Vermarktung.Buch ? V.Schreibtage : 0.0, a!.Erwartet, V.Ankommen(1) * (_buecher.Any(b => b.FahrtNr == fahrt && b.Film == (was == Vermarktung.Film)) ? V.ZweitesBuch : 1)),
                };
                aus.Add(new(fahrt, t.Ziel, t.Route, t.Tag, was, K.Geld.DarfVermarkten(wer, fahrt, was), K.Geld.Rechte(fahrt), tage, geld, a?.Vorschuss ?? 0, Rund(basis * dazu)));
            }
        }
        return aus;
    }
    public IReadOnlyList<Vermarktungsarbeit> Vermarktungsarbeiten(int wer) => _arbeit.Values.Where(a => a.Wer == wer).Select(a => new Vermarktungsarbeit(a.Nr, a.Fahrt, _touren[_stoff[a.Fahrt]].Ziel, a.Was, a.Seit, a.Bis == DateOnly.MaxValue ? null : a.Bis, Anteil(a), a.Vertrag, Resttage(a)) { Tage = Insgesamt(a) }).ToArray();
    private double Insgesamt(Arbeit a) => a.Was == Vermarktung.Film ? 0 : a.Was == Vermarktung.Vortraege && a.Bis != DateOnly.MaxValue ? a.Tage : Braucht(a);
    private double Braucht(Arbeit a) => a.Was switch { Vermarktung.Interviews => V.InterviewTage, Vermarktung.Vortraege => V.ReiseAb, _ => V.Schreibtage };
    private double Resttage(Arbeit a) => a.Bis == DateOnly.MaxValue ? Math.Max(0, Braucht(a) - a.Tage) : Math.Max(0, a.Bis.DayNumber - K.Heute.DayNumber);
    private double Anteil(Arbeit a) => Math.Clamp(a.Bis == DateOnly.MaxValue ? a.Tage / Braucht(a) : (K.Heute.DayNumber - a.Seit.DayNumber) / (double)Math.Max(1, a.Bis.DayNumber - a.Seit.DayNumber), 0, 1);
    public IReadOnlyList<Buchangabe> Buecher(int wer = 0) => wer == 0 ? _buecher : _buecher.Where(b => b.Wer == wer).ToArray();
    public IReadOnlyList<Lesepflicht> Lesungen(int wer) => _lesungen.Where(l => l.Wer == wer).Select(l => new Lesepflicht(l.Fahrt, _touren[_stoff[l.Fahrt]].Ziel, l.Film, l.Soll, (int)l.Gemacht, l.Bis)).ToArray();
    public int AbendeFrei(int wer) => AbendeUebrig(wer);

    public bool BeginneVermarktung(int fahrtNr, Vermarktung was, bool gegenDieAbsprache = false)
    {
        if (!K.SpielerLebt || Vermarktungswege(K.Spieler).FirstOrDefault(w => w.FahrtNr == fahrtNr && w.Was == was) is not { } weg || !weg.Erlaubt && !gegenDieAbsprache) return false; bool ja = false;
        K.Verteiler.Schritt(() => ja = Beginne(K.Spieler, fahrtNr, was, 0, weg.Erlaubt ? 0 : 1)); return ja;
    }

    /// <summary>Wieder zuhause: Reporter rufen an. Er wählt, wie viel er aus der Tour macht.</summary>
    private void FrageSpieler(int fahrt, bool trotzdem, bool spaeter = false)
    {
        if (!HatRekord(K.Spieler, fahrt) || Stoff(fahrt) is not { } t) return; var wege = Vermarktungswege(K.Spieler).Where(w => w.FahrtNr == fahrt).ToArray(); if (wege.Length == 0) return; string ziel = Bergname(t.Ziel);
        if (!trotzdem && wege.All(w => !w.Erlaubt))
        {
            if (spaeter || K.Geld.Rechte(fahrt) != Rechtestufe.AllesDemLeiter) return;
            // Jeder fragt sich das nach derselben Regel. Hier ist es nur der Vorschlag seiner Figur
            K.Fragen.Stelle("ruhm/trotzdem", Ruhmtexte.Von("karriere_ruhm.trotzdem_frage", ("wer", NameVon(t.Leiter)), ("ziel", ziel)), new[] { Ruhmtexte.Von("karriere_ruhm.trotzdem_nein"), Ruhmtexte.Von("karriere_ruhm.trotzdem_ja") }, Traut(K.Spieler, t) ? 1 : 0, 0, K.Heute.AddDays(30), 0, fahrt); return;
        }
        var darf = wege.Where(w => (w.Erlaubt || trotzdem) && w.Was != Vermarktung.Film).Select(w => w.Was).ToArray(); if (!spaeter && !trotzdem && wege.Any(w => !w.Erlaubt)) Merke(K.Heute.AddYears(1).AddDays(1), "ruhm/markt", K.Spieler, fahrt, "spaeter"); if (darf.Length == 0) return;
        // Jede Antwort nimmt die davor mit dazu
        var antworten = new List<TextRef> { Ruhmtexte.Von("karriere_ruhm.vermarkten_nichts") }; foreach (var w in darf) antworten.Add(Ruhmtexte.Von((antworten.Count > 1 ? "karriere_ruhm.vermarkten_dazu_" : "karriere_ruhm.vermarkten_") + w.ToString().ToLowerInvariant(), ("tage", w == Vermarktung.Interviews ? V.InterviewTage : w == Vermarktung.Vortraege ? V.ReiseAb : V.Schreibtage), ("geld", wege.First(x => x.Was == w).Vorschuss)));
        int art = Machart(K.Spieler), vorschlag = art == 0 ? 0 : art == 1 ? Array.IndexOf(darf, Vermarktung.Interviews) + 1 : darf.Length;
        K.Fragen.Stelle("ruhm/vermarkten", Ruhmtexte.Von("karriere_ruhm.vermarkten_frage", ("ziel", ziel)), antworten, vorschlag, 0, K.Heute.AddDays(30), 0, fahrt, (trotzdem ? "!" : "") + string.Join(',', darf.Select(w => (int)w)));
    }

    private void NimmtSichVor(int fahrt, string darf, int wahl)
    {
        if (!K.SpielerLebt || wahl == 0) return; bool trotzdem = darf.StartsWith('!'); foreach (var w in darf.TrimStart('!').Split(',').Take(wahl).Select(x => (Vermarktung)int.Parse(x, System.Globalization.CultureInfo.InvariantCulture)))
        {
            Beginne(K.Spieler, fahrt, w, 0, trotzdem && !K.Geld.DarfVermarkten(K.Spieler, fahrt, w) ? 1 : 0);
            // Interviews und Vorträge stehen gleich im Kalender, soweit der Tag noch frei ist. Schreiben kommt in den Wochenplan, das legt er selbst fest
            if (w == Vermarktung.Interviews) Trage("interviews", (int)V.InterviewTage, false, fahrt); else if (w == Vermarktung.Vortraege) Trage("vortrag", Math.Min(V.ReiseAb, AbendeUebrig(K.Spieler)), true, fahrt);
        }
    }
    private void Trage(string was, int zahl, bool auchAbends, int fahrt)
    {
        for (int i = 1; zahl > 0 && i <= 120; i++)
        {
            var tag = K.Heute.AddDays(i); if (K.Kalender.Einzeln(tag) || !auchAbends && K.Geld.Arbeitet(K.Spieler, tag) || !K.Fahrten.Frei(K.Spieler, tag, tag.AddDays(1))) continue;
            K.Kalender.SetzeTag(tag, new Tagesplan(new Karriere.Tat(was, fahrt.ToString(System.Globalization.CultureInfo.InvariantCulture)))); zahl--;
        }
    }

    /// <summary>Ein Tag mit Interviews oder am Schreibtisch. Ohne genaue Angabe zählt das Älteste.</summary>
    private void Tut(Tagesanteil t, Vermarktung was)
    {
        int fahrt = Stelle(t); if (_arbeit.Values.Where(a => a.Wer == t.Wer && a.Was == was).OrderByDescending(a => a.Fahrt == fahrt).ThenBy(a => a.Nr).FirstOrDefault() is { } a) Schreibt(a, t.Anteil);
    }
    private void Schreibt(Arbeit a, double tage) { a.Tage = Math.Round(a.Tage + tage, 4); if (a.Tage >= Braucht(a) - 1e-3) Fertig(a); }

    /// <summary>Ein Abend vor Publikum: höchstens 20 im Monat und 40 im Jahr. Ab Ruhm 300 gibt es Geld, sonst nur die Reise.</summary>
    private void Vortrag(int wer, int fahrt)
    {
        if (fahrt > 0 && Stoff(fahrt) is null) fahrt = 0; if (AbendeUebrig(wer) <= 0 || ImMonat(wer) >= V.AbendeImMonat) return; var a = _arbeit.Values.FirstOrDefault(x => x.Wer == wer && x.Was == Vermarktung.Vortraege && (fahrt == 0 || x.Fahrt == fahrt)); if (a is not null) fahrt = a.Fahrt;
        else if (fahrt > 0 && !K.Geld.DarfVermarkten(wer, fahrt, Vermarktung.Vortraege)) fahrt = 0;
        else if (fahrt > 0 && Beginne(wer, fahrt, Vermarktung.Vortraege, 0, 0)) a = _arbeit.Values.Last();
        // ANNAHME: Nach einem Jahr ist die Geschichte erzählt, dann zählt nur noch der Name, wie im Beispiel bei P271
        bool frisch = fahrt > 0 && Stoff(fahrt)!.Tag.AddYears(V.FrischJahre) >= K.Heute.AddMonths(-1) || a is not null; ZaehleAbende(wer, 1); int geld = Ruhm(wer) >= V.BezahltAb ? Ganz(V.G.Vortragshonorar(Erzaehlwert(wer, frisch ? fahrt : 0))) : 0;
        if (a is not null) { a.Verdient += geld; if (geld > 0) K.Geld.Bekomme(wer, geld, Einnahme.Vortrag); Schreibt(a, 1); } else if (geld > 0) K.Geld.Bekomme(wer, geld, Einnahme.Vortrag);
    }
    private int ImMonat(int wer) => _abende.TryGetValue(wer, out var a) && a.Monat == Monat(K.Heute) ? a.ImMonat : 0;
    private void ZaehleAbende(int wer, int zahl) { int schon = V.AbendeImJahr - AbendeUebrig(wer), monat = ImMonat(wer); _abende[wer] = (K.Heute.Year, schon + zahl, Monat(K.Heute), monat + zahl); }

    // ---- Lesungen (P254) -----------------------------------------------------------------------------------------------------------------------------------

    private void Lesung(int wer, double anteil)
    {
        if (_lesungen.FirstOrDefault(l => l.Wer == wer && l.Gemacht < l.Soll) is not { } l) return; int vorher = (int)l.Gemacht; l.Gemacht = Math.Min(l.Soll, Math.Round(l.Gemacht + anteil, 4)); if ((int)l.Gemacht == vorher) return;
        if (Ruhm(wer) >= V.BezahltAb) K.Geld.Bekomme(wer, Ganz(V.G.Vortragshonorar(Erzaehlwert(wer, l.Fahrt))), Einnahme.Vortrag); if (l.Gemacht >= l.Soll) K.Kalender.Streiche(l.Termin);
    }
    /// <summary>Wer verletzt ist, ist entschuldigt.</summary>
    private void LesungenVorbei(int fahrt, bool film, bool abgesagt = false)
    {
        int i = _lesungen.FindIndex(l => l.Fahrt == fahrt && l.Film == film); if (i < 0) return; var l = _lesungen[i]; _lesungen.RemoveAt(i); if (l.Gemacht >= l.Soll || K.Leute.KrankBis(l.Wer) is not null && !abgesagt) return; if (abgesagt) K.Kalender.Streiche(l.Termin);
        K.Geld.LesungenAusgelassen(l.Wer); if (l.Wer == K.Spieler) Schicke(Postart.Verlag, Postweg.Brief, 0, l.Wer, _touren[_stoff[fahrt]].Ziel, Ruhmtexte.Von("karriere_ruhm.post_lesungen", ("ziel", Bergname(_touren[_stoff[fahrt]].Ziel))), 3);
    }

    /// <summary>Im Basislager und auf dem Schiff zählt ein freier Tag wie ein halber Schreibtag (P254). Hat er die Expedition selbst gespielt, stehen seine Schreibtage genau fest (Anfrage 54). ANNAHME für alle anderen: ein fester Teil der Tage am Berg.</summary>
    private readonly SortedSet<int> _imLager = new();
    private void SchriebImLager(ImBasislager m) { _imLager.Add(m.Fahrt.Nr); if (m.Geschrieben > 0 && _arbeit.Values.FirstOrDefault(a => a.Wer == m.Wer && a.Was == Vermarktung.Buch) is { } a) Schreibt(a, m.Geschrieben); }
    private void SchriebUnterwegs(Fahrt f)
    {
        bool selbst = _imLager.Remove(f.Nr); if (!K.SpielerLebt || !f.Leute.Contains(K.Spieler) || f.Art != Fahrtart.Expedition || _arbeit.Values.FirstOrDefault(a => a.Wer == K.Spieler && a.Was == Vermarktung.Buch) is not { } a) return;
        int hin = f.BergAb.DayNumber - f.Abreise.DayNumber, zurueck = f.Rueckkehr.DayNumber - f.BergBis.DayNumber - 1; double frei = (selbst ? 0 : (f.BergBis.DayNumber - f.BergAb.DayNumber + 1) * V.FreiAmBerg) + (hin >= V.SchiffAb ? hin : 0) + (zurueck >= V.SchiffAb ? zurueck : 0); Schreibt(a, frei * V.Unterwegs);
    }

    /// <summary>Werbung mit seinem Gesicht, einmal im Jahr ab Ruhm 300 (P143).</summary>
    private void Werbung()
    {
        if (!K.SpielerLebt || Ruhm(K.Spieler) is var r && r < V.BezahltAb || K.Geld.Beruf(K.Spieler) == Berufe.Staat) return; int geld = Ganz(r * V.WerbungJeRuhm);
        K.Fragen.Stelle("ruhm/werbung", Ruhmtexte.Von("karriere_ruhm.werbung_frage", ("geld", geld)), new[] { Ruhmtexte.Von("karriere_ruhm.werbung_ja"), Ruhmtexte.Von("karriere_ruhm.werbung_nein") }, V.MagNicht.Any(Zuege(K.Spieler).Contains) ? 1 : 0, 1, K.Heute.AddDays(30), 0, geld);
    }

    // ---- Spielstand -----------------------------------------------------------------------------------------------------------------------------------------

    private void SchreibeVermarktung(JsonObject teil)
    {
        teil["arbeit"] = new JsonArray(_arbeit.Values.Select(a => (JsonNode?)new JsonArray(a.Nr, a.Wer, a.Fahrt, a.Vertrag, a.Trotzdem, (int)a.Was, a.Tage, a.Seit.DayNumber, a.Bis.DayNumber, a.Verdient)).ToArray()); teil["arbeitnr"] = _naechsteArbeit; if (_imLager.Count > 0) teil["imlager"] = Zahlen(_imLager);
        teil["buecher"] = new JsonArray(_buecher.Select(b => (JsonNode?)new JsonArray(b.Wer, b.FahrtNr, b.Tag.DayNumber, b.Film ? 1 : 0, b.Ankommen, b.Einnahmen)).ToArray()); teil["lesungen"] = new JsonArray(_lesungen.Select(l => (JsonNode?)new JsonArray(l.Wer, l.Fahrt, l.Soll, l.Gemacht, l.Bis.DayNumber, l.Film ? 1 : 0, l.Termin)).ToArray());
        teil["stoff"] = Zahlen(_stoff.SelectMany(s => new[] { s.Key, s.Value })); teil["vorab"] = Zahlen(_vorab.SelectMany(s => new[] { s.Key, s.Value })); teil["abende"] = Zahlen(_abende.Where(a => a.Value.Jahr == K.Heute.Year).SelectMany(a => new[] { a.Key, a.Value.Jahr, a.Value.Zahl, a.Value.Monat, a.Value.ImMonat }));
    }
    private void LiesVermarktung(JsonObject teil)
    {
        if (teil["arbeit"] is not JsonArray l) return; static int I(JsonNode? n) => n!.GetValue<int>(); static DateOnly T(JsonNode? n) => DateOnly.FromDayNumber(I(n));
        int[] s = Zahlen(teil["stoff"]), v = Zahlen(teil["vorab"]), e = Zahlen(teil["abende"]); for (int i = 0; i < s.Length; i += 2) _stoff[s[i]] = s[i + 1]; for (int i = 0; i < v.Length; i += 2) _vorab[v[i]] = v[i + 1]; for (int i = 0; i < e.Length; i += 5) _abende[e[i]] = (e[i + 1], e[i + 2], e[i + 3], e[i + 4]);
        foreach (var a in l) { long nr = a![0]!.GetValue<long>(); _arbeit[nr] = new Arbeit { Nr = nr, Wer = I(a[1]), Fahrt = I(a[2]), Vertrag = I(a[3]), Trotzdem = I(a[4]), Was = (Vermarktung)I(a[5]), Tage = a[6]!.GetValue<double>(), Seit = T(a[7]), Bis = T(a[8]), Verdient = I(a[9]) }; } _naechsteArbeit = teil["arbeitnr"]!.GetValue<long>(); foreach (int f in Zahlen(teil["imlager"])) _imLager.Add(f);
        foreach (var b in teil["buecher"]!.AsArray()) { int wer = I(b![0]), fahrt = I(b[1]); bool film = I(b[3]) != 0; string ziel = _touren[_stoff[fahrt]].Ziel; _buecher.Add(new(wer, fahrt, ziel, T(b[2]), film, Titel(fahrt, wer, ziel, film), b[4]!.GetValue<double>(), I(b[5]))); }
        foreach (var x in teil["lesungen"]!.AsArray()) _lesungen.Add(new Lesereise { Wer = I(x![0]), Fahrt = I(x[1]), Soll = I(x[2]), Gemacht = x[3]!.GetValue<double>(), Bis = T(x[4]), Film = I(x[5]) != 0, Termin = x[6]!.GetValue<long>() });
    }
}

/// <summary>Die Zahlen für Interviews, Vorträge, Bücher und Filme, aus ruhm.json, geld.json, geld_auftreiben.json und erzaehlen.json.</summary>
public sealed class Marktregeln
{
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Karriereregeln, Marktregeln> Schon = new();
    public static Marktregeln Von(Karriereregeln r, Anlage a) => Schon.GetValue(r, x => new Marktregeln(x, a));
    public Geldregeln G { get; }
    public double Interviews { get; } public double Vortraege { get; } public double ZweitesBuch { get; } public double InterviewTage { get; } public double Schreibtage { get; } public double Unterwegs { get; } public double FreiAmBerg { get; } public double WerbungJeRuhm { get; }
    public int ReiseAb { get; } public int AbendeImMonat { get; } public int AbendeImJahr { get; } public int FilmMonate { get; } public int SchiffAb { get; } public int FrischJahre { get; } public int BezahltAb { get; } public int BuchAbWert { get; } public int DavonLeben { get; } public int TitelZahl { get; } public int LesungenMonate { get; } public int SelbstFilmenAb { get; }
    public string[] MagNicht { get; } public string[] Plus { get; } public string[] Minus { get; }
    private readonly (double Geld, double Ruhm)[] _ankommen; private readonly (int Bis, int Zahl)[] _lesungen; private readonly int _darueber;

    private Marktregeln(Karriereregeln r, Anlage anlage)
    {
        G = Geldthema.Regeln(r, anlage); JsonElement v = r.Daten["ruhm"].GetProperty("vermarktung"), z = v.GetProperty("zeit"), w = v.GetProperty("wer"), b = r.Daten["geld_auftreiben"].GetProperty("buch"), l = b.GetProperty("lesungen"), g = r.Daten["geld"].GetProperty("geschichte"), e = r.Daten["erzaehlen"].GetProperty("vermarktung_der_anderen");
        double D(JsonElement x, string n) => x.GetProperty(n).GetDouble(); int I(JsonElement x, string n) => x.GetProperty(n).GetInt32(); string[] S(JsonElement x) => x.EnumerateArray().Select(y => y.GetString()!.ToLowerInvariant()).ToArray();
        (Interviews, Vortraege, ZweitesBuch) = (D(v, "interviews"), D(v, "vortraege"), D(v, "zweites_buch")); _ankommen = v.GetProperty("ankommen").EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble())).ToArray(); TitelZahl = I(v, "titel");
        (InterviewTage, ReiseAb, AbendeImMonat, AbendeImJahr, FilmMonate, FreiAmBerg, SchiffAb, FrischJahre) = (D(z, "interviews_tage"), I(z, "reise_ab_abenden"), I(z, "abende_im_monat"), I(z, "abende_im_jahr"), I(z, "film_monate"), D(z, "frei_am_berg"), I(z, "schiff_ab_tagen"), I(z, "geschichte_zaehlt_jahre"));
        (BuchAbWert, DavonLeben, Schreibtage, LesungenMonate, BezahltAb, _darueber) = (I(w, "buch_ab_wert"), I(w, "ziel_davon_leben"), D(b, "schreibtage"), I(l, "in_monaten"), I(l, "bezahlt_ab_ruhm"), I(l, "darueber")); _lesungen = l.GetProperty("nach_vorschuss_bis").EnumerateArray().Select(x => (x[0].GetInt32(), x[1].GetInt32())).ToArray();
        Unterwegs = b.GetProperty("unterwegs").EnumerateObject().First().Value.GetDouble(); WerbungJeRuhm = D(g, "ruhm_mal"); SelbstFilmenAb = I(g, "selbst_filmen_ab");
        MagNicht = S(r.Daten["geld_auftreiben"].GetProperty("angebote").GetProperty("mag_das_nicht")); Plus = S(e.GetProperty("plus")); Minus = S(e.GetProperty("minus"));
    }
    /// <summary>Wer zwei oder drei Dinge davon hat, unterschreibt nie etwas (P253).</summary>
    public bool Nie(IReadOnlySet<string> zuege) => MagNicht.Count(zuege.Contains) >= 2;
    /// <summary>Was er nach seinem Charakter aus einer Tour macht (P293): 0 nichts, 1 Interviews, 2 dazu Vorträge und ein Buch, 3 alles, was man ihm anbietet.</summary>
    public int Art(IReadOnlySet<string> zuege, bool lebtDavonOderWillEs) => Nie(zuege) ? 0 : lebtDavonOderWillEs ? 3 : Math.Sign(Plus.Count(zuege.Contains) - Minus.Count(zuege.Contains)) + 1;
    /// <summary>Was ein Buch oder Film für den Ruhm bringt, je nachdem, wie es beim Geld ankam (P191).</summary>
    public double Ankommen(double geld) => _ankommen.OrderBy(a => Math.Abs(a.Geld - geld)).First().Ruhm;
    public int Lesungen(int vorschuss) { foreach (var (bis, zahl) in _lesungen) if (vorschuss <= bis) return zahl; return _darueber; }
}
