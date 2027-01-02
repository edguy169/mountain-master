using MountainMaster.Kern.AndereTeams;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Wer für eine Firma am Everest und auf anderen hohen Bergen führt (P166). Seile, Spur und Kunden am Berg selbst macht der Bergteil
public sealed partial class Expeditionsthema
{
    private void VerbindeFirmen()
    {
        K.Fragen.BeiAntwort("expeditionen/firma", (q, wahl) => { if (wahl == 0 && K.SpielerLebt && !FuehrtFirma(K.Spieler, q.Angabe.Split('|')[0], q.Angabe.Split('|')[1], DateOnly.FromDayNumber((int)q.Zahl))) Sage(Text("firma_geht_nicht"), 0); });
        Faellig("expeditionen/firmaende", v => FirmaFertig((int)v.Zahl));
    }
    public bool Firmenfahrt(int fahrtNr) => _exp.TryGetValue(fahrtNr, out var x) ? x.Marken.ContainsKey("firma") : _stelltFirma;
    /// <summary>Gerade wird eine Fahrt für eine Firma gebucht. Schon bei der ersten Meldung davon müssen alle wissen, dass die Firma alles regelt (WM-NACHFIX, 5E N4).</summary>
    private bool _stelltFirma;

    public bool FirmaVonSelbst(Fahrt f) => Firmenfahrt(f.Nr) && !(K.Seiten.SpieltAmBerg && K.SpielerLebt && f.Leiter == K.Spieler && K.Zeit.HatKarte(f.Ziel));

    /// <summary>
    /// Jeden Januar suchen die Firmen für jedes Team einen echten Leiter. Aus dem Westen kommen nur Bergführer mit Lebenswerk ab 3.000, aus Nepal jeder Bergführer, beide mit Höhe ab 7. Bis 2009 zuerst die aus dem Westen, danach zuerst die Nepalesen. Reichen die Leute nicht, bleibt der Leiter namenlos.
    /// </summary>
    private void FirmenImJanuar()
    {
        int jahr = K.Heute.Year; var regeln = K.Kern.Teamregeln.Firmen; if (jahr < regeln.Wege.Min(w => w.Jahr)) return; var l = R.Firmen.GetProperty("leiter"); double werk = l.GetProperty("westen").GetProperty("lebenswerk_ab").GetDouble(), hoehe = l.GetProperty("westen").GetProperty("hoehe_ab").GetDouble();
        bool Westen(int w) => K.Ruhm.Lebenswerk(w) >= werk && K.Leute.Koennen(w, Faehigkeit.Hoehe) >= hoehe; var nepal = K.Planung.Landsleute("Nepal").Where(w => K.Geld.Beruf(w) == Geld.Berufe.Bergfuehrer && K.Leute.Koennen(w, Faehigkeit.Hoehe) >= hoehe && w != K.Spieler).OrderByDescending(w => K.Leute.Koennen(w, Faehigkeit.Hoehe)).ThenBy(w => w).ToArray(); var west = R.Laender.Where(c => c is not ("NEPALESE" or "CHINESE")).SelectMany(c => K.Planung.Landsleute(K.Regeln.LandDeutsch(c))).Distinct().Where(w => w != K.Spieler && K.Leute.KannKlettern(w) && K.Leute.Rolle(w) == Leuterolle.Kletterer && Westen(w) && K.Geld.Beruf(w) == Geld.Berufe.Bergfuehrer).OrderByDescending(K.Ruhm.Lebenswerk).ThenBy(w => w).ToArray();
        var wer = new Queue<int>((jahr <= 2009 ? west.Concat(nepal) : nepal.Concat(west)).Distinct().Where(w => !FirmaFragtNicht(w, jahr))); if (K.SpielerLebt && K.Spieler != 0 && SelbstDran(K.Spieler) && !FirmaFragtNicht(K.Spieler, jahr) && Westen(K.Spieler) && K.Leute.KannKlettern(K.Spieler) && K.Geld.DarfBeruf(K.Spieler, Geld.Berufe.Bergfuehrer) == Berufshindernis.Keins) FirmaFragt(regeln, jahr);
        foreach (var weg in regeln.Wege) if (jahr >= weg.Jahr && weg.Ziel is { } ziel && weg.Route is { } route && K.Regeln.Berge.Finde(ziel) is not null) for (int i = regeln.Gruppe(weg, jahr).Teams; i > 0 && wer.Count > 0;) if (FuehrtFirma(wer.Dequeue(), ziel, route, Firmenstart(ziel, jahr, weg.Saison))) i--;
    }
    private static DateOnly Firmenstart(string ziel, int jahr, string saison) => saison.StartsWith("Herbst", StringComparison.Ordinal) ? new DateOnly(jahr, 9, 1) : saison.StartsWith("Fr", StringComparison.Ordinal) ? new DateOnly(jahr, 4, 1) : new DateOnly(jahr, 6, 10);

    /// <summary>Jeden Januar ein Angebot für das Frühjahr am Everest, ab 2010 auch eines für den Herbst.</summary>
    private void FirmaFragt(Firmenregeln r, int jahr)
    {
        var a = R.Firmen.GetProperty("angebot_spieler"); foreach (bool herbst in new[] { false, true }) { if (jahr < I(a, herbst ? "herbst_ab" : "everest_ab") || Angebotsweg(r, jahr, herbst) is not { Ziel: { } ziel, Route: { } route } weg) continue; var ab = Firmenstart(ziel, jahr, weg.Saison); K.Fragen.Stelle("expeditionen/firma", Text("frage_firma", ("ziel", Berg(ziel)), ("monat", Monat(ab)), ("tage", Firmentage), ("m", Firmenlohn(K.Spieler))), new[] { Zusage(Text("firma_ja"), Text("firma_ja_unterwegs"), was => Text("firma_ja_absagen", ("was", was)), ab, ab.AddDays(Firmentage + 20)), Text("firma_nein") }, 1, 1, K.Heute.AddDays(30), 0, ab.DayNumber, ziel + "|" + route, Anhaltegrund.Einladung); }
    }
    /// <summary>Im Frühjahr geht es auf den Everest. Im Herbst fragt eine der Firmen, die dann unterwegs sind. ANNAHME: Je mehr Teams dort sind, desto eher kommt das Angebot von dort.</summary>
    private Firmenregeln.Normalweg? Angebotsweg(Firmenregeln r, int jahr, bool herbst)
    {
        var l = r.Wege.Where(w => w.Jahr <= jahr && w.Ziel is not null && w.Route is not null && K.Regeln.Berge.Finde(w.Ziel) is not null && (herbst ? w.Saison == "Herbst" : w.Ziel == r.Wege[0].Ziel)).SelectMany(w => Enumerable.Repeat(w, r.Gruppe(w, jahr).Teams)).ToArray(); return l.Length == 0 ? null : l[(int)(Fest(herbst ? "firma_herbst" : "firma_fruehjahr", K.Spieler, new DateOnly(jahr, 1, 1)) * l.Length)];
    }
    /// <summary>
    /// Er hat zugesagt und fährt doch nicht. Mit gutem Grund macht das nichts. Sonst zählt es wie bei einem Verein als schlechte Tour (P247). ANNAHME: Dazu fragt ihn im nächsten Januar keine Firma.
    /// </summary>
    private readonly SortedDictionary<int, int> _firmaPause = new();
    public bool FirmaAbsagenKostet(int wer) => !GuterGrund(wer);
    private void FirmaAbgesagt(Fahrt f, Platzgrund grund) { if (grund != Platzgrund.Abgesagt || !Firmenfahrt(f.Nr) || !K.Bestand.Lebt(f.Leiter)) return; if (GuterGrund(f.Leiter)) return; NotiereBilanz(f.Leiter, R.BilanzAbgesagt); _firmaPause[f.Leiter] = K.Heute.Year + 1; }
    private bool FirmaFragtNicht(int wer, int jahr) => _firmaPause.TryGetValue(wer, out int bis) && jahr <= bis;
    private int Firmentage => I(R.Annahmen.GetProperty("firma_tage"), "tage"); private int Firmenlohn(int wer) => (int)Math.Round(K.Geld.Fuehrerlohn(wer) * Firmentage);

    /// <summary>Solange er dort arbeitet, hat er keine Zeit für eigene Touren. Die Firma zahlt Reise, Genehmigung und Ausrüstung.</summary>
    private bool FuehrtFirma(int wer, string ziel, string route, DateOnly ab)
    {
        if (ab <= K.Heute || !K.Leute.KannKlettern(wer)) return false; if (SelbstDran(wer) && K.Planung.WasFaelltWeg(ab, ab.AddDays(Firmentage + 20)) is null) return false; if (SelbstDran(wer)) K.Planung.MachtFrei(ab, ab.AddDays(Firmentage + 20)); Fahrt? neu; _stelltFirma = true; try { neu = K.Fahrten.Plane(new Fahrtplan(Kennung, Fahrtart.Expedition, ziel, route, wer, new[] { wer }, ab, Firmentage)).Fahrt; } finally { _stelltFirma = false; } if (neu is not { } f) return false; var x = _exp[f.Nr] = new Expedition { Nr = f.Nr, Plan = new Aufstellung(Expeditionsart.Unterstuetzt, 1, 1, 0, new int[4], 0) }; x.Marken["firma"] = x.Marken["besuch"] = x.Marken["material"] = 1; x.Abgemacht[wer] = new Absprache(Beitragsart.Pro, Firmenlohn(wer)); K.Geld.SetzeBeitrag(f.Nr, wer, Beitragsart.Pro, Firmenlohn(wer)); return true;
    }

    /// <summary>
    /// Ein Firmenteam ist eine Gruppe, gewürfelt wird für alle zusammen. ANNAHME: Im Konzept steht nicht, wie oft sie hinaufkommen. Es gelten die Werte, die an der Belagerung am Everest gemessen sind.
    /// </summary>
    public bool RechneFirma(Fahrt f) { if (!Firmenfahrt(f.Nr)) return false; Merke(f.BergBis > K.Heute ? f.BergBis : K.Heute.AddDays(1), "expeditionen/firmaende", 0, f.Nr); return true; }
    private void FirmaFertig(int nr)
    {
        if (K.Fahrten.Finde(nr) is not { Stand: Fahrtstand.AmBerg } f) return; var a = R.Annahmen.GetProperty("firma_ausgang"); int wer = f.Leiter; bool ich = wer == K.Spieler && K.SpielerLebt, lebt = K.Bestand.Lebt(wer); if (lebt && Wuerfel.Random() < a.GetProperty("tot").GetDouble()) { K.Leute.Stirbt(wer, Todesart.AmBerg, f.Ziel); lebt = false; }
        bool oben = lebt && Wuerfel.Random() < a.GetProperty("gipfel").GetDouble(); if (ich && lebt) Sage(Text(oben ? "firma_oben" : "firma_umgekehrt", ("ziel", Berg(f.Ziel)), ("m", Firmenlohn(wer))), 0); K.Zeit.BeendeBerg(f, oben ? new Bergergebnis(new[] { wer }, K.Heute, f.Route, false, true) : Bergergebnis.Umgekehrt);
    }
}
