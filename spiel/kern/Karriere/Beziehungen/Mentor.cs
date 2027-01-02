using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Beziehungen;

internal sealed partial class Beziehungsdaten
{
    private UInt128 _mentorNie, _mentorZwei, _mentorPlus, _mentorMinus; private int _mentorBraucht, _mentorHalbrente, _elite, _aussergewoehnlich;
    public (double Besser, int Aelter, int Aktiv, int Halbrente, int Spieler, double Ende) Mentorpass { get; private set; }
    public (double Vertraut, double Kontrollierend, double Zurueck) Fuersprache { get; private set; }
    public UInt128 MentorZahlt { get; private set; }
    public double MentorAnteil { get; private set; }
    /// <summary>ANNAHME: Unter 30, einmal im Jahr, einer der zehn Besten, und die Probetour klappt bei den anderen zur Hälfte, so wie in der Vorlage mentor_welt_probe.</summary>
    public const int MentorBisAlter = 30, MentorBeste = 10; public const double Probetour = .5;
    private void LiesMentor(JsonElement d)
    {
        (_mentorNie, _mentorZwei, _mentorPlus, _mentorMinus) = (Maske(d.GetProperty("nie")), Maske(d.GetProperty("plus_2")), Maske(d.GetProperty("plus")), Maske(d.GetProperty("minus")));
        (_mentorBraucht, _mentorHalbrente, _elite, _aussergewoehnlich) = (G(d, "braucht_punkte"), G(d, "halbrente"), G(d.GetProperty("talent_des_schuelers"), "elite"), G(d.GetProperty("talent_des_schuelers"), "aussergewoehnlich"));
        var m = d.GetProperty("muss_passen"); var h = m.GetProperty("schueler_hoechstens"); Mentorpass = (Z(m, "punkte_besser_im_schwerpunkt_des_schuelers"), G(m, "jahre_aelter"), G(h, "aktiv"), G(h, "halbrente"), G(h, "spieler"), Z(d.GetProperty("ende"), "schueler_fehlen_weniger_als_punkte"));
        var f = d.GetProperty("fuersprache"); Fuersprache = (Z(f, "leiter_vertraut_ihm_ab"), Z(f, "kontrollierend_ab"), Z(f, "faellt_zurueck")); var b = d.GetProperty("bezahlt_fuer_ihn"); (MentorZahlt, MentorAnteil) = (Maske(b.GetProperty("wer")), Z(b, "hoechstens_anteil_erspartes"));
    }
    /// <summary>Ist er der Typ dafür (Vorlage mentor_probe)?</summary>
    public bool WillMentorSein(UInt128 z, Talentstufe schueler, bool halbrente) => (z & _mentorNie) == 0 &&
        2 * Zahl(z, _mentorZwei) + Zahl(z, _mentorPlus) - Zahl(z, _mentorMinus) + (schueler == Talentstufe.Elite ? _elite : schueler == Talentstufe.Aussergewoehnlich ? _aussergewoehnlich : 0) + (halbrente ? _mentorHalbrente : 0) >= _mentorBraucht;
}

// Mentor und Schützling (P273), für den Spieler genauso wie für die anderen
public sealed partial class Beziehungsthema
{
    private sealed class Lehrer { public readonly List<int> Mentoren = new(); }
    private Angaben<Lehrer> _mentor = null!;
    private readonly Dictionary<int, SortedSet<int>> _schueler = new();
    /// <summary>Für wen auf welcher Fahrt jemand ein Wort eingelegt hat.</summary>
    private readonly Dictionary<(int Fahrt, int Schueler), int> _fuersprache = new();
    /// <summary>Die Probetour des Spielers: Nummer der Fahrt und der mögliche Mentor.</summary>
    private int _probe, _probeMit;

    private void VerbindeMentor()
    {
        _mentor = NeueAngaben("mentor", (Lehrer l) => new JsonArray(l.Mentoren.Select(x => (JsonNode?)x).ToArray()), n => { var l = new Lehrer(); l.Mentoren.AddRange(n.AsArray().Select(x => x!.GetValue<int>())); return l; });
        Auf<WeltSteht>(_ => { if (K.SpielerLebt) foreach (int m in K.Leute.MentorenAmAnfang(K.Spieler)) if (Lebt(m)) Nimm(m, K.Spieler, true); });
        Auf<NichtDabei>(m => { if (m.Fahrt.Art == Fahrtart.Expedition && m.Fahrt.Stand == Fahrtstand.Geplant) PlatzFrei(m.Fahrt); });
        Auf<GeldFehlt>(m => HilftMitGeld(m.Wer, m.Betrag));
        Auf<FahrtGeplatzt>(m => { if (m.Fahrt.Nr == _probe) _probe = 0; });
        Frage("mentor_annehmen", (f, w) => { if (w == 0 && WuerdeMentorOhneTyp(K.Spieler, f.Von)) Nimm(K.Spieler, f.Von); });
        Frage("mentor_angebot", (f, w) => { if (w == 0 && Lebt(f.Von)) Nimm(f.Von, K.Spieler); });
        Frage("fuersprache", (f, w) => { if (w == 0 && K.Fahrten.Finde((int)f.Zahl) is { Stand: Fahrtstand.Geplant } x) Mitgenommen(f.Von, int.Parse(f.Angabe, System.Globalization.CultureInfo.InvariantCulture), x); });
        Frage("platz_angebot", (f, w) => { if (w == 0 && K.Fahrten.Finde((int)f.Zahl) is { Stand: Fahrtstand.Geplant } x) Mitgenommen(f.Von, K.Spieler, x); });
        Frage("mentor_zahlt", (f, w) => { if (w != 1) Zahlt(K.Spieler, f.Von, w == 0 ? (int)f.Zahl : (int)f.Zahl / 2); });
    }

    // ---- Wer ist der Richtige? --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie gut jemand in dem ist, worin der Schützling stark ist. ANNAHME: Bei Allroundern zählt der Schnitt aus Fels, Eis und Ausdauer.</summary>
    private double Kann(int wer, Schwerpunkt feld)
    {
        IReadOnlyList<Faehigkeit> f = feld == Schwerpunkt.Allrounder ? Allround : Hoechstwerte.Hauptfeld(feld); if (f.Count == 0) f = Allround;
        double s = 0; foreach (var x in f) s += K.Leute.Koennen(wer, x); return s / f.Count;
    }
    private static readonly Faehigkeit[] Allround = { Faehigkeit.Fels, Faehigkeit.Eis, Faehigkeit.Ausdauer };
    private double Vorsprung(int mentor, int schueler) { var feld = Wer(schueler).Schwerpunkt; return Kann(mentor, feld) - Kann(schueler, feld); }
    private bool InHalbrente(int wer) => K.Ruhm.Stand(wer) != Karrierestand.Aktiv || K.Bestand[wer].Art == Personenart.Legende;
    private int SchuelerHoechstens(int m) => IstSpieler(m) ? D.Mentorpass.Spieler : InHalbrente(m) ? D.Mentorpass.Halbrente : D.Mentorpass.Aktiv;

    private bool WuerdeMentorOhneTyp(int m, int s) => m != s && Lebt(m) && Lebt(s) && K.Bestand[m].Art is Personenart.Kletterer or Personenart.Legende && !IstMentor(m, s) && Wer(s).Geburtstag.DayNumber - Wer(m).Geburtstag.DayNumber >= D.Mentorpass.Aelter * Jahr && Schuetzlinge(m).Count < SchuelerHoechstens(m) && Vorsprung(m, s) >= D.Mentorpass.Besser;
    public bool WuerdeMentor(int mentor, int schueler) => WuerdeMentorOhneTyp(mentor, schueler) && D.WillMentorSein(Zuege(mentor), Wer(schueler).Talent, InHalbrente(mentor)) && D.Gegensaetze(Zuege(mentor), Zuege(schueler)) == 0;

    public int? Mentor(int wer) => _mentor.Finde(wer)?.Mentoren.Where(Lebt).Cast<int?>().FirstOrDefault();
    public IReadOnlyList<int> Mentoren(int wer) => _mentor.Finde(wer)?.Mentoren.Where(Lebt).ToArray() ?? Array.Empty<int>();
    public IReadOnlyList<int> Schuetzlinge(int mentor) => _schueler.TryGetValue(mentor, out var l) ? l.Where(Lebt).ToArray() : Array.Empty<int>();
    private bool IstMentor(int mentor, int von) => _mentor.Finde(von)?.Mentoren.Contains(mentor) == true;

    private void Nimm(int m, int s, bool vonFrueher = false)
    {
        if (IstMentor(m, s)) return;
        if (_mentor.Finde(s) is not { } l) _mentor[s] = l = new();
        l.Mentoren.Add(m); if (!_schueler.TryGetValue(m, out var z)) _schueler[m] = z = new(); z.Add(s);
        LerntKennen(m, s, Kennenlernort.Tour);
        if (vonFrueher) return;
        // Er lernt nach und nach die Leute seines Mentors kennen, die engsten gleich (P87)
        foreach (int x in Freunde(m).OrderByDescending(x => Sympathie(m, x)).ThenBy(x => x).Take(2)) if (x != s) LerntKennen(s, x, Kennenlernort.UeberFreunde);
        if (IstSpieler(s)) Schreibe(m, TextRef.Von("karriere_beziehungen.hast_mentor", ("wer", Name(m)))); else if (IstSpieler(m)) Schreibe(s, TextRef.Von("karriere_beziehungen.hast_schuetzling", ("wer", Name(s))));
        Melde(new MentorGefunden(s, m));
    }

    public void BeendeMentor(int mentor, int schueler)
    {
        if (_mentor.Finde(schueler) is not { } l || !l.Mentoren.Remove(mentor)) return;
        if (l.Mentoren.Count == 0) _mentor.Entferne(schueler);
        if (_schueler.TryGetValue(mentor, out var z) && z.Remove(schueler) && z.Count == 0) _schueler.Remove(mentor);
        if (IstSpieler(schueler)) Schreibe(mentor, TextRef.Von("karriere_beziehungen.mentor_eingeholt", ("wer", Name(mentor)))); else if (IstSpieler(mentor)) Schreibe(schueler, TextRef.Von("karriere_beziehungen.schuetzling_so_gut", ("wer", Name(schueler))));
        Melde(new MentorZuEnde(schueler, mentor));
    }
    private void VergissMentor(int wer)
    {
        if (K.SpielerLebt && wer != K.Spieler && IstMentor(wer, K.Spieler)) Schreibe(wer, TextRef.Von("karriere_beziehungen.mentor_tot", ("wer", Name(wer))));        // sonst wechselt der Mentor still (WM-FUNDE S F9)
        if (_mentor.Finde(wer) is { } l) foreach (int m in l.Mentoren) if (_schueler.TryGetValue(m, out var z) && z.Remove(wer) && z.Count == 0) _schueler.Remove(m);
        _mentor.Entferne(wer);
        if (_schueler.Remove(wer, out var s)) foreach (int x in s) if (_mentor.Finde(x) is { } y && y.Mentoren.Remove(wer) && y.Mentoren.Count == 0) _mentor.Entferne(x);
    }
    /// <summary>Fehlt weniger als ein halber Punkt, sind sie einfach Freunde.</summary>
    private void Eingeholt(int schueler) { foreach (int m in Mentoren(schueler)) if (Vorsprung(m, schueler) < D.Mentorpass.Ende) BeendeMentor(m, schueler); }

    // ---- Einmal im Jahr suchen (P273) -------------------------------------------------------------------------------------------------------------------------------

    private bool Sucht(int wer) => K.Bestand.Alter(wer) is >= 16 and < Beziehungsdaten.MentorBisAlter && Mentor(wer) is null && K.Leute.KannKlettern(wer) && K.Bestand[wer].Art == Personenart.Kletterer && K.Planung.Bedeutung(wer) != Bedeutung.Hobby;

    private void JahrMentor(int wer)
    {
        Eingeholt(wer);
        if (!Sucht(wer) || _kennt.Finde(wer) is not { } b) return;
        // Wen er kennt, und über einen gemeinsamen Bekannten, dem er mehr als 50 vertraut, auch dessen Leute (P84)
        var kandidaten = new SortedSet<int>();
        foreach (var k in b.Leute) { kandidaten.Add(k.Wer); if (Vertrauen(wer, k.Wer) >= D.Berg.Grundwert && Lebt(k.Wer) && _kennt.Finde(k.Wer) is { } c) foreach (var x in c.Leute) kandidaten.Add(x.Wer); }
        var feld = Wer(wer).Schwerpunkt; double ich = Kann(wer, feld); int alt = Wer(wer).Geburtstag.DayNumber;
        var beste = kandidaten.Where(m => m != wer && Lebt(m) && K.Bestand[m].Art is Personenart.Kletterer or Personenart.Legende && alt - Wer(m).Geburtstag.DayNumber >= D.Mentorpass.Aelter * Jahr).Select(m => (Wer: m, Kann: Kann(m, feld))).Where(x => x.Kann - ich >= D.Mentorpass.Besser)
            .OrderByDescending(x => x.Kann).ThenBy(x => x.Wer).Take(Beziehungsdaten.MentorBeste).ToArray();
        if (beste.Length == 0) return;
        int gefragt = Wuerfel.Choice(beste).Wer;
        if (IstSpieler(gefragt))
        {
            if (WuerdeMentorOhneTyp(gefragt, wer)) Stelle("mentor_annehmen", TextRef.Von("karriere_beziehungen.frage_mentor_annehmen", ("wer", Name(wer)), ("alter", K.Bestand.Alter(wer))), new[] { "mentor_ja", "mentor_nein" }, WuerdeMentor(gefragt, wer) ? 0 : 1, 1, 30, wer);
            return;
        }
        if (WuerdeMentor(gefragt, wer) && Wuerfel.Random() < Beziehungsdaten.Probetour) Nimm(gefragt, wer);
    }

    public Privatantwort FragtMentor(int wen)
    {
        int ich = K.Spieler;
        if (!K.SpielerLebt || _probe != 0 || !Lebt(wen) || Mentoren(ich).Count > 0 && K.Bestand.Alter(ich) >= Beziehungsdaten.MentorBisAlter || !K.Leute.KannKlettern(ich) || !Erreicht(ich, wen)) return Privatantwort.GehtNicht;
        if (!WuerdeMentor(wen, ich)) { Schreibe(wen, TextRef.Von("karriere_beziehungen.mentor_nein_" + (Vorsprung(wen, ich) < D.Mentorpass.Besser ? "nicht_besser" : Wer(ich).Geburtstag.DayNumber - Wer(wen).Geburtstag.DayNumber < D.Mentorpass.Aelter * Jahr ? "zu_jung" : Schuetzlinge(wen).Count >= SchuelerHoechstens(wen) ? "voll" : "will_nicht"), ("wer", Name(wen)))); return Privatantwort.Nein; }
        return PlaneProbetour(wen) ? Privatantwort.Ja : Privatantwort.GehtNicht;
    }
    /// <summary>Nach einer gemeinsamen Tour kann man es selbst anbieten (P273). Wer einen Mentor sucht, sagt ja.</summary>
    public Privatantwort BietetMentor(int wen) { int ich = K.Spieler; if (!K.SpielerLebt || Hindernis(Bitte.Lehren, wen) is not null) return Privatantwort.GehtNicht; Nimm(ich, wen); return Privatantwort.Ja; }
    public bool DarfFragen(int wer, int wen) => Erreicht(wer, wen) && (Kennt(wer, wen) || Wer(wer).Land == Wer(wen).Land || !Startregeln.Staatskader(Wer(wer).Land, K.Heute.Year) && !Startregeln.Staatskader(Wer(wen).Land, K.Heute.Year));
    /// <summary>Man kennt sich, oder ein Bekannter kennt ihn, dem man vertraut (P84).</summary>
    private bool Erreicht(int wer, int wen) => Kennt(wer, wen) || HoertZu(wen, wer) || _kennt.Finde(wer) is { } b && b.Leute.Any(k => Lebt(k.Wer) && Kennt(k.Wer, wen) && Vertrauen(k.Wer, wer) >= D.Berg.Grundwert);

    /// <summary>Ab Ansehen 300 hören im eigenen Land auch Fremde zu, die selbst unter 1.000 haben, ab 1.000 alle dort und im Ausland alle unter 3.000, ab 3.000 jeder (P84).</summary>
    private bool HoertZu(int fremder, int wem)
    {
        double a = K.Ruhm.Gehoer(wem), b = K.Ruhm.Ansehen(fremder); bool land = Wer(fremder).Land == Wer(wem).Land;
        return a >= 3000 || a >= 1000 && (land || b < 3000) || a >= 300 && land && b < 1000;
    }

    /// <summary>Eine Route bei ihm in der Nähe, deren schwerste Stelle einen Punkt schwerer ist, als man kann. ANNAHME: in den nächsten sechs Wochen, sobald beide frei haben.</summary>
    private bool PlaneProbetour(int mentor)
    {
        int ich = K.Spieler; bool eis = Wer(ich).Schwerpunkt == Schwerpunkt.EisMixed; if (TourZuZweit(mentor, ich, Wer(ich)[eis ? Faehigkeit.Eis : Faehigkeit.Fels] + 1, true) is not { } f) return false;
        (_probe, _probeMit) = (f.Nr, mentor); Schreibe(mentor, TextRef.Von("karriere_beziehungen.probetour_geplant", ("wer", Name(mentor)), ("ziel", K.Regeln.Berge[f.Ziel].Name), ("am", Datum(f.Abreise.DayNumber)))); return true;
    }
    /// <summary>Eine kleine Tour zu zweit in der Gegend dessen, der führt. Gesucht wird die bekannte Route, deren schwerste Stelle dem am nächsten kommt. Nichts, wenn es keinen Termin gibt.</summary>
    /// <param name="genau">Bei der Probetour zählt die Schwere, egal ob darüber oder darunter. Sonst höchstens so schwer.</param>
    private Fahrt? TourZuZweit(int mentor, int ich, double soll, bool genau) => SucheTour(mentor, ich, soll, genau) is { } t ? MachAus(mentor, ich, t.Ziel, t.Route, t.Ab, t.Tage) : null;
    private Fahrt? MachAus(int leiter, int ich, string ziel, string route, DateOnly ab, int tage) { LerntKennen(ich, leiter, Kennenlernort.UeberFreunde); return K.Fahrten.Plane(new Fahrtplan(Kennung, Fahrtart.Tour, ziel, route, leiter, new[] { leiter, ich }, ab, tage)).Fahrt; }
    private (string Ziel, string Route, DateOnly Ab, int Tage)? SucheTour(int mentor, int ich, double soll, bool genau)
    {
        string ziel = "", route = ""; double abstand = 99;
        foreach (string z in K.Zeit.Hausberge(mentor).Take(40))
            foreach (var r in K.Fern.Routen(z)) if (r.Bekannt && Math.Abs(Math.Max(r.Fels, r.Eis) - soll) is var a && a < abstand && (genau || Math.Max(r.Fels, r.Eis) <= soll) && r.Stunden < 20) (ziel, route, abstand) = (z, r.Id, a);
        if (ziel.Length == 0) return null;
        int tage = K.Zeit.Bergtage(ziel, Fahrtart.Tour);
        for (int t = 7; t < 42; t += 7)
        {
            var ab = K.Heute.AddDays(t); if (K.Expeditionen.Genehmigung(ziel, ab, 2).Stand == Genehmigungsstand.Gesperrt || !K.Fahrten.Frei(ich, ab, ab.AddDays(tage + 6)) || !K.Fahrten.Frei(mentor, ab, ab.AddDays(tage + 6))) continue;
            return (ziel, route, ab, tage);
        }
        return null;
    }

    // ---- Nach einer Tour -------------------------------------------------------------------------------------------------------------------------------------------------

    private void NachTourMentor(Fahrt f, Bergergebnis e, int[] da)
    {
        // Was der Schützling beim Leiter gewinnt oder verliert, bekommt der Mentor zur Hälfte ab
        foreach (var ((fahrt, s), m) in _fuersprache.Where(x => x.Key.Fahrt == f.Nr).ToArray())
        {
            _fuersprache.Remove((fahrt, s)); int i = _folgen.FindIndex(x => x.Fahrt == f.Nr && x.Wer == f.Leiter && x.Zu == s);
            if (i >= 0 && Lebt(m) && Lebt(f.Leiter)) Wirkt(f.Leiter, m, _folgen[i].V * D.Fuersprache.Zurueck, 0);
        }
        foreach (int s in da)
        {
            foreach (int m in Mentoren(s)) if (e.Oben.Contains(s)) FreutSich(m, s, f);
            Eingeholt(s);
        }
        if (_probe == f.Nr)
        {
            // Durchgefallen ist man nur, wenn er wegen einem umkehren oder einen herausholen musste
            int m = _probeMit; _probe = 0; int ich = K.Spieler;
            if (!Lebt(ich) || !Lebt(m)) return;
            bool klappt = e.Oben.Contains(m) || e.Oben.Contains(ich) || K.Leute.KrankBis(ich) is null && !_folgen.Any(x => x.Fahrt == f.Nr && x.Wer == m && x.Zu == ich && x.V < 0);
            if (klappt) Nimm(m, ich); else Schreibe(m, TextRef.Von("karriere_beziehungen.probetour_nichts", ("wer", Name(m))));
            return;
        }
        // Nach jeder anderen gemeinsamen Tour kann er es selbst anbieten. ANNAHME: Das tut er, wenn sie schon Freunde sind
        if (da.Length > 6) return;
        foreach (int s in da)
        {
            if (!Sucht(s)) continue;
            foreach (int m in da)
            {
                if (m == s || Stufe(m, s) < Freundschaft.Freund || IstSpieler(m) || !WuerdeMentor(m, s)) continue;
                if (IstSpieler(s)) Stelle("mentor_angebot", TextRef.Von("karriere_beziehungen.frage_mentor_angebot", ("wer", Name(m))), new[] { "mentor_ja", "mentor_nein" }, 0, 1, 30, m); else Nimm(m, s);
                break;
            }
        }
    }

    /// <summary>Schafft der Schützling ein Ziel, freut er sich halb so viel wie über ein eigenes.</summary>
    private void FreutSich(int mentor, int schueler, Fahrt f)
    {
        if (f.Leute.Contains(mentor)) return;
        double plus = D.ZielGewinn[K.Planung.Lebenstraum(schueler)?.Berg == f.Ziel ? 3 : f.Art == Fahrtart.Expedition ? 2 : 1] / 2;
        K.Leute.Erholt(mentor, plus / Math.Max(1.0, K.Geld.Haushalt(mentor).VerfassungFrei));
    }

    // ---- Ein Wort einlegen (P273) -----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Ein Platz ist frei geworden. Wer dabei ist oder den Leiter kennt, schlägt seinen Schützling vor.</summary>
    private void PlatzFrei(Fahrt f)
    {
        if (f.Abreise <= K.Heute || !Lebt(f.Leiter)) return;
        if (FragtNachSchuetzling(f)) return;
        var mentoren = f.Leute.Concat(Bekannte(f.Leiter)).Distinct().Where(m => !IstSpieler(m) && _schueler.ContainsKey(m)).Order().ToArray();
        foreach (int m in mentoren) foreach (int s in Schuetzlinge(m)) if (LegtWortEin(m, s, f.Nr)) return;
    }

    /// <summary>Nur auf eine Expedition und nur mit einer Aufgabe am Berg, die er sich zutraut. Im Staatskader bestimmt der Staat.</summary>
    private bool PasstAufDenPlatz(int mentor, int schueler, Fahrt f) => f is { Stand: Fahrtstand.Geplant, Art: Fahrtart.Expedition } && IstMentor(mentor, schueler) && !f.Leute.Contains(schueler) && K.Leute.KannKlettern(schueler) && K.Fahrten.Frei(schueler, f.Abreise, f.Rueckkehr) && !K.Expeditionen.Verein(f.Leiter).StartsWith("staat", StringComparison.OrdinalIgnoreCase)
        && K.Planung.KaemeMit(schueler, f.Leiter, f.Ziel, f.Abreise, f.Rueckkehr).Ja;
    public bool LegtWortEin(int mentor, int schueler, int fahrtNr)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { } f || !PasstAufDenPlatz(mentor, schueler, f)) return false;
        if (IstSpieler(f.Leiter) && !IstSpieler(mentor))
        {
            Fragt("fuersprache", TextRef.Von("karriere_beziehungen.frage_fuersprache", ("wer", Name(mentor)), ("schueler", Name(schueler))), new[] { TextRef.Von("karriere_beziehungen.antwort_nimmt_ihn", ("schueler", Name(schueler))), TextRef.Von("karriere_beziehungen.antwort_nimmt_ihn_nicht", ("wer", Name(mentor))) }, 0, 1, Frist(f.Abreise, 14), mentor, f.Nr, schueler.ToString(System.Globalization.CultureInfo.InvariantCulture), Anhaltegrund.Einladung);
            return f.Leute.Contains(schueler);
        }
        if (mentor != f.Leiter && Vertrauen(f.Leiter, mentor) < ((Wesen(f.Leiter) & Entscheiden.Wesen.Kontrollierend) != 0 ? D.Fuersprache.Kontrollierend : D.Fuersprache.Vertraut)) return false;
        if (IstSpieler(schueler)) { Stelle2("platz_angebot", TextRef.Von("karriere_beziehungen.frage_platz_angebot", ("wer", Name(mentor)), ("ziel", K.Regeln.Berge[f.Ziel].Name), ("leiter", Name(f.Leiter)), ("dabei", f.Leute.Contains(mentor) ? 1 : 0)), new[] { "ist_dabei", "nicht_dabei" }, 0, 1, Frist(f.Abreise, 14), mentor, f.Nr, schueler); return f.Leute.Contains(schueler); }
        return Mitgenommen(mentor, schueler, f);
    }
    private void Stelle2(string art, TextRef text, string[] antworten, int vorschlag, int ohne, DateOnly bis, int von, long zahl, int angabe) => Fragt(art, text, antworten.Select(a => TextRef.Von("karriere_beziehungen.antwort_" + a, text.Werte.Select(w => (w.Key, (object)w.Value)).ToArray())).ToArray(), vorschlag, ohne, bis, von, zahl, angabe.ToString(System.Globalization.CultureInfo.InvariantCulture), Anhaltegrund.Einladung);
    private bool Mitgenommen(int mentor, int schueler, Fahrt f)
    {
        if (!Lebt(schueler) || !K.Leute.KannKlettern(schueler) || !K.Fahrten.Dazu(f, schueler)) return false;
        _fuersprache[(f.Nr, schueler)] = mentor; LerntKennen(schueler, f.Leiter, Kennenlernort.UeberFreunde);
        return true;
    }

    // ---- Die Selbstkosten übernehmen (P273) -------------------------------------------------------------------------------------------------------------------------------------

    private bool KoennteZahlen(int mentor, int betrag) => Lebt(mentor) && betrag <= D.MentorAnteil * Math.Max(0, K.Geld.Konto(mentor)) && !(K.Planung.Lebenstraum(mentor) is { Berg.Length: > 0 } t && K.Fahrten.Von(mentor).Any(f => f.Ziel == t.Berg)) && GeldGrenze(mentor, false) >= 1;
    private void HilftMitGeld(int schueler, int betrag)
    {
        if (betrag <= 0) return;
        foreach (int m in Mentoren(schueler))
        {
            if (!KoennteZahlen(m, betrag)) continue;
            if (IstSpieler(m)) { Stelle("mentor_zahlt", TextRef.Von("karriere_beziehungen.frage_mentor_zahlt", ("wer", Name(schueler)), ("betrag", betrag)), new[] { "zahlt", "zahlt_nicht", "zahlt_die_haelfte" }, (Zuege(m) & D.MentorZahlt) != 0 ? 0 : 1, 1, 7, schueler, betrag); return; }
            if ((Zuege(m) & D.MentorZahlt) == 0) continue;
            Zahlt(m, schueler, betrag); return;
        }
    }
    private void Zahlt(int mentor, int schueler, int betrag)
    {
        if (!Lebt(schueler) || !K.Geld.Zahle(mentor, betrag, Zahlgrund.Sonstiges)) return;
        K.Geld.Bekomme(schueler, betrag, Einnahme.Sonstiges); Aendere(schueler, mentor, D.Berg.Werte(Leiten.Folgeart.Geholfen).Vertrauen, D.Berg.Werte(Leiten.Folgeart.Geholfen).Sympathie);
        if (IstSpieler(schueler)) Schreibe(mentor, TextRef.Von("karriere_beziehungen.mentor_hat_gezahlt", ("wer", Name(mentor)), ("betrag", betrag)));
    }

    private void SchreibeMentor(JsonObject teil)
    {
        if (_probe != 0) teil["probetour"] = new JsonArray(_probe, _probeMit);
        if (_fuersprache.Count > 0) teil["fuersprache"] = new JsonArray(_fuersprache.OrderBy(x => x.Key).SelectMany(x => new JsonNode?[] { x.Key.Fahrt, x.Key.Schueler, x.Value }).ToArray());
    }
    private void LiesMentor(JsonObject teil)
    {
        if (teil["probetour"] is JsonArray p) (_probe, _probeMit) = (p[0]!.GetValue<int>(), p[1]!.GetValue<int>());
        foreach (var x in (teil["fuersprache"]?.AsArray() ?? new JsonArray()).Chunk(3)) _fuersprache[(x[0]!.GetValue<int>(), x[1]!.GetValue<int>())] = x[2]!.GetValue<int>();
        foreach (var p2 in K.Bestand.Lebende) if (_mentor.Finde(p2.Nummer) is { } l) foreach (int m in l.Mentoren) { if (!_schueler.TryGetValue(m, out var z)) _schueler[m] = z = new(); z.Add(p2.Nummer); }
    }
}
