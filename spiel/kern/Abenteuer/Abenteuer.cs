using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Abenteuer;

/// <summary>
/// Ein Abenteuer ohne Klettern, Tag für Tag (P46, P344). Es ist dieselbe Mechanik wie am Berg: Tempo, Last, Energie, Wetter, Körper, Kopf und Entscheidungen kommen aus den vorhandenen Regeln (<see cref="Abenteuerumfeld"/>).
/// Es geht mit und ohne Spieler. Ist er dabei und ändert sich etwas, steht eine <see cref="Frage"/> da, und der Tag geht mit <see cref="Antworte"/> weiter.
/// </summary>
public sealed partial class Abenteuer
{
    public Abenteuerkarte Karte { get; } public Abenteuerangabe Angabe { get; } public Abenteuerumfeld U { get; } public Abenteuerwetter Wetter { get; }
    private readonly Zufall _w; private readonly Beziehungen? _bez; private readonly Zusammenhalt _zusammen = new(); private readonly Bodenart[] _boden; private readonly double _schlafsackKg, _seilKg; private readonly bool _seil;
    public DateOnly Beginn { get; } public DateOnly Heute { get; private set; }
    public int TagNr => Heute.DayNumber - Beginn.DayNumber + 1;
    /// <summary>Alle Gruppen. Am Anfang ist es eine, sie kann sich teilen.</summary>
    public List<Abenteuergruppe> Gruppen { get; } = new();
    public bool Fertig => Frage is null && !Gruppen.Any(g => g.Aktiv);
    /// <summary>Was passiert ist, das Älteste zuerst. Wer es erzählt hat, leert die Liste.</summary>
    public List<Abenteuerereignis> Ereignisse { get; } = new();
    /// <summary>Wer wen zurückgelassen hat, das zählt auch danach noch (F31).</summary>
    public List<(int Wer, int Wen)> Zurueckgelassen { get; } = new();
    /// <summary>Was die Körper gemeldet haben, nur vom letzten Tag.</summary>
    public List<Koerpermeldung> Meldungen { get; } = new();
    /// <summary>Die letzten zwei Wochen.</summary>
    public List<Abenteuertag> Tage { get; } = new();
    public Abenteuerfrage? Frage { get; private set; }
    /// <summary>So viele sind losgegangen.</summary>
    public int Losgegangen { get; private set; }
    /// <summary>Wer am Ziel ist und seit wann.</summary>
    public SortedDictionary<int, DateOnly> AmZiel { get; } = new();
    /// <summary>Wer wann und bei welchem Kilometer starb, für den Bericht (FIX-13, Fund 46).</summary>
    public SortedDictionary<int, (DateOnly Tag, double Uhr, double Km)> Tode { get; } = new();
    internal const string Raeuber = "raeuber";
    /// <summary>War vor ihnen noch niemand da (P339)?</summary>
    public bool Neuland { get; private set; }
    public Rettungsdienst Dienst { get; }
    /// <summary>Ein Einsatz der Rettung, bezahlt wird er hinterher (P151).</summary>
    public Action<Rettungseinsatz>? Bezahlt { get; set; }
    /// <summary>Nach jedem Tag, etwa um zu speichern.</summary>
    public Action? TagVorbei { get; set; }
    /// <summary>Was ein Tag dieser Gruppe gebracht hat, für das Lernen in der Karriere (F31).</summary>
    public Action<Abenteuergruppe>? TagGelebt { get; set; }
    /// <summary>Was der Spieler ein für alle Mal zum Wasser im Weg gesagt hat.</summary>
    public Wasserwahl Wasserwahl { get; set; }
    /// <summary>Ziehen sie auf Schnee und Eis einen Schlitten, oder tragen sie alles?</summary>
    public bool Schlitten { get; set; } = true;
    /// <summary>Gehört auf diesem Weg ein Seil ins Gepäck?</summary>
    public bool MitSeil => _seil;
    private int _dran;

    public Abenteuer(Abenteuerkarte karte, Abenteuerumfeld umfeld, Abenteuerwetter wetter, Rettungsdienst dienst, DateOnly beginn, bool neuland, Zufall wurf, Beziehungen? beziehungen = null)
    {
        Karte = karte; U = umfeld; Angabe = umfeld.R.Angabe(karte.Ziel); Wetter = wetter; Dienst = dienst; Beginn = Heute = beginn; Neuland = neuland; _w = wurf; _bez = beziehungen; _boden = karte.Abschnitte.Select(a => umfeld.R.Boden(Angabe, a.Boden)).ToArray();
        foreach (var a in karte.Abschnitte) foreach (var g in a.Gefahren) umfeld.R.RegelFuer(g.Art); double Kg(string teil) => umfeld.Markt.Teil(teil).Modelle.LastOrDefault(m => m.GibtEs(beginn.Year))?.Kg ?? 0; _schlafsackKg = Kg(Packliste.Schlafsack); _seilKg = Kg(Teil.Seil); for (int i = 0; i < karte.Punkte; i++) _seil |= karte.Spalten(i) > 0;
    }

    // ---- Tempo (P96, P344) ----------------------------------------------------------------------------------------------------------------------------

    public Bodenart Boden(Abschnitt a) => _boden[a.Nr];
    /// <summary>Wer selbst geht und trägt.</summary>
    private static IEnumerable<Mitglied> Geher(Abenteuergruppe g) { foreach (var l in g.Lebende) if (!g.Mitgenommen.Contains(l.Nummer) && !g.InSpalte.ContainsKey(l.Nummer)) yield return l; }

    /// <summary>Stunden für einen Kilometer ohne Last. Auf und ab zählen wie am Berg: Die längere Zeit zählt ganz, die kürzere halb.</summary>
    private double StundenJeKm(Mitglied m, Abschnitt a, double hoehe, int richtung)
    {
        var b = _boden[a.Nr]; var k = m.Koerper; double wert = U.Bw.GehMischung(k.Koennen(Faehigkeit.Ausdauer), k.Koennen(Faehigkeit.Eis), k.Koennen(Faehigkeit.Orientierung), b.Eis), auf = (richtung > 0 ? a.Aufstieg : a.Abstieg) / a.Km, ab = (richtung > 0 ? a.Abstieg : a.Aufstieg) / a.Km;
        double eben = U.Bw.GehStunden(wert, 1000, 0), hoch = U.Bw.GehStunden(wert, 0, auf) + U.Bw.GehStunden(wert, 0, -ab); return (Math.Max(eben, hoch) + Math.Min(eben, hoch) / 2) * U.Bw.BodenMal(0, b.Boden, b.Schnee, false) * U.Bw.HoeheMal(hoehe, false, false) * Math.Max(1, k.Gehen.Zeit);
    }

    // ---- Last (P66, P344) -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was jemand hier voll beladen mitnimmt. Auf Schnee und Eis zieht er dreimal so viel auf dem Schlitten.</summary>
    public double KannTragen(Mitglied m, Abschnitt a, double hoehe) { bool eis = _boden[a.Nr].Eis; return U.Bw.KannTragen(m.Koerper.Koennen(Faehigkeit.Kraft), hoehe, eis ? Bewegungsregeln.Lastgelaende.Schnee : Bewegungsregeln.Lastgelaende.Weg) * (eis && Schlitten ? U.R.SchlittenMal : 1); }
    /// <summary>Zelte, Schlafsäcke, Seile und Funk.</summary>
    public double GepaeckKg(Abenteuergruppe g) { int n = g.Lebende.Count(); return n * (U.Lager.SchlafplatzKg + _schlafsackKg) + (_seil ? (n + 1) / 2 * _seilKg : 0) + (g.Funk ? U.FunkKg(Beginn.Year) : 0); }
    /// <summary>Was die Leute selbst schleppen, ohne das, was die Kamele tragen.</summary>
    public double LastKg(Abenteuergruppe g) => Math.Max(0, GepaeckKg(g) + g.Rationen * U.Lager.RationKg + g.Wasser - (g.Kamele - AufKamelen(g)) * U.R.KamelKg);
    /// <summary>Anteil der vollen Last, die alle zusammen tragen können. 1 heißt voll beladen.</summary>
    public double Anteil(Abenteuergruppe g, Abschnitt a, double hoehe, double? kg = null) { double kann = 0; foreach (var m in Geher(g)) kann += KannTragen(m, a, hoehe); return kann <= 0 ? 0 : (kg ?? LastKg(g)) / kann; }
    /// <summary>ANNAHME: Geht nicht alles auf einmal mit, holen sie den Rest nach und gehen das Stück mehrmals.</summary>
    private (int Male, double Anteil) Gaenge(double anteil) { int n = anteil <= U.Bw.LastHoechstens + 1e-9 ? 1 : (int)Math.Ceiling(anteil / U.Bw.LastHoechstens - 1e-9); return (n, anteil / n); }

    /// <summary>So lange braucht die Gruppe für einen Kilometer, der Langsamste bestimmt das Tempo.</summary>
    private double StundenJeKm(Abenteuergruppe g, Abschnitt a, double hoehe, int richtung, double anteil, Mitglied[]? nur = null, double wind = 1)
    {
        double t = 0; foreach (var m in nur ?? Geher(g)) t = Math.Max(t, StundenJeKm(m, a, hoehe, richtung)); var (n, last) = Gaenge(anteil); return t * wind * (n * U.Bw.LastZeit(last) + n - 1) * (g.Mitgenommen.Count > AufKamelen(g) ? 2 : 1);       // mit einem, der getragen oder gestützt wird, dauert es doppelt so lang (P184, P322)
    }

    /// <summary>Eine Stunde hier für den Körper. Im Schnee wechseln sie sich beim Spuren ab.</summary>
    private Stueck Stunde(Abenteuergruppe g, Mitglied m, int platz, Abschnitt a, double von, double bis, double stunden, double anteil, double uhr)
    {
        var b = _boden[a.Nr]; var (_, last) = Gaenge(anteil); return new Stueck { Kletterer = m.Nummer, Tag = Heute, Uhr = uhr % 24, Stunden = stunden, FeldVon = -1, FeldBis = -1, HoeheVon = von, HoeheBis = bis, Art = b.Schnee == Schneestufe.Keiner ? Stueckart.Gehen : Stueckart.Spuren, Boden = b.Boden, Schnee = b.Schnee, PlatzInReihe = b.Schnee == Schneestufe.Keiner ? 0 : Math.Min(4, platz + 1), LastAnteil = last };
    }

    /// <summary>So viele Stunden am Tag hält die Gruppe hier auf Dauer durch, höchstens acht: was sie ausgibt, muss in der Nacht und im Zelt wieder hereinkommen.</summary>
    private double StundenAmTag(Abenteuergruppe g, Abschnitt a, double hoehe, double anteil, Mitglied[]? nur = null)
    {
        double h = U.R.GehenStunden, bauen = Zeltbau(g, a, hoehe, false); var platz = new Rastplatz(Platzart.Zelt); var luft = new Umgebung(Heute, hoehe, 0, 0); int i = 0, n = Math.Max(1, Geher(g).Count());
        foreach (var m in nur ?? Geher(g)) { double je = U.K.Kosten(m.Koerper, Stunde(g, m, Math.Min(1, i++), a, hoehe, hoehe, 1, anteil, 8), false), her = U.K.NachtBringt(m.Koerper, 8, platz, luft, false) + U.K.PauseBringt(m.Koerper, 24 - 8 - U.R.GehenStunden - 1, luft, false); if (je > 0) h = Math.Min(h, Math.Min(her, 100 - U.R.EnergieMindestens) / je - bauen * Aufbau(m, hoehe) / je); } return Math.Max(1, h);
    }

    /// <summary>Stunden, bis abends alle Zelte stehen (P123).</summary>
    private double Zeltbau(Abenteuergruppe g, Abschnitt a, double hoehe, bool sturm)
    {
        bool eis = _boden[a.Nr].Eis; if (!_zeltStunden.TryGetValue(eis, out double h)) _zeltStunden[eis] = h = U.Lager.Moeglich(eis ? 0 : 3, 0, eis, false, false, 3, 0).First(x => x.Was == Unterkunft.Zelt).Stunden; return U.Lager.Baustunden(new Bauplatz(Unterkunft.Zelt, h), g.Lebende.Count(), hoehe, sturm, Ueberleben(g), true);
    }
    private readonly Dictionary<bool, double> _zeltStunden = new();
    /// <summary>Was ihn eine Stunde Arbeit am Zelt kostet.</summary>
    private double Aufbau(Mitglied m, double hoehe) => U.K.Kosten(m.Koerper, new Stueck { Kletterer = m.Nummer, Tag = Heute, Uhr = 0, Stunden = 1, FeldVon = -1, FeldBis = -1, HoeheVon = hoehe, HoeheBis = hoehe, Art = Stueckart.Gehen }, false);

    /// <summary>In so vielen Tagen ist er wieder gesund, 0 wenn ihm nichts fehlt, was ihn aufhält.</summary>
    private static double Wieder(Mitglied m) { double d = 0; foreach (var l in m.Koerper.Leiden) d = Math.Max(d, l.Heiltage * l.Rest); return d; }

    /// <summary>So viele Tage rechnen sie von hier bis zu diesem Kilometer, samt Pausentagen und den Sturmtagen, die um diese Zeit üblich sind.</summary>
    /// <param name="esser">So viele essen mit, die Last wird jeden Tag leichter.</param>
    public double TageBis(Abenteuergruppe g, double nach)
    {
        int r = nach >= g.Km ? 1 : -1; double km = g.Km, tage = 0, kg = LastKg(g); int esser = g.Lebende.Count(); double jeTag = g.Kamele > 0 ? 0 : esser * U.Lager.RationKg; if (!Geher(g).Any()) return 999;
        // Wer nur ein paar Tage krank ist, hält sie nur so lange auf
        double krank = 0; foreach (var m in Geher(g)) if (Wieder(m) is <= 7 and > 0 and var d) krank = Math.Max(krank, d); Mitglied[]? gesund = krank > 0 ? Geher(g).Where(m => Wieder(m) is 0 or > 7).ToArray() : null; if (gesund is { Length: 0 }) gesund = null;
        double Wind(int nachTagen) => _boden[Karte.AbschnittBei(Math.Clamp(km, 0, Karte.LaengeKm - 1e-6)).Nr].Boden == Untergrund.Dschungel ? 1 : U.WindMal(Wetter.Zone, Karte.Hoehe(km), Heute.AddDays(Math.Min(3000, nachTagen)).Month);
        while ((nach - km) * r > 1e-6)
        {
            var a = Karte.AbschnittBei(r > 0 ? km : Math.Max(0, km - 1e-6)); double ende = r > 0 ? Math.Min(nach, Math.Min(a.Bis, km + 100)) : Math.Max(nach, Math.Max(a.Von, km - 100)); if (Math.Abs(ende - km) < 1e-6) ende = r > 0 ? Math.Min(nach, km + 1) : Math.Max(nach, km - 1);
            double hoehe = Karte.Hoehe((km + ende) / 2), an = Anteil(g, a, hoehe, kg); var nur = tage >= krank ? gesund : null; if (gesund is not null && nur is null) ende = km + r * Math.Min(Math.Abs(ende - km), Math.Max(1, (krank - tage) * 8 / Math.Max(.01, StundenJeKm(g, a, hoehe, r, an, null, Wind((int)tage))))); double h = Math.Abs(ende - km) * StundenJeKm(g, a, hoehe, r, an, nur, Wind((int)tage)), t = h / StundenAmTag(g, a, hoehe, an, nur) / (1 - Math.Max(1.0 / U.R.PauseAlle, _boden[a.Nr].Boden == Untergrund.Dschungel ? 0 : U.Sturmanteil(Wetter.Zone, Heute.AddDays((int)Math.Min(3000, tage)).Month))); tage += t; kg = Math.Max(GepaeckKg(g), kg - t * jeTag); km = ende;
        }
        return tage;
    }

    // ---- Vorräte (P344) ---------------------------------------------------------------------------------------------------------------------------------

    private bool Wueste => Angabe.Art == Abenteuerart.Wueste;
    private double Ueberleben(Abenteuergruppe g) { double u = 0; foreach (var l in g.Lebende) if (l.Koerper.EntscheidetMit) u = Math.Max(u, l.Koerper.Koennen(Faehigkeit.Ueberleben)); return u; }
    /// <summary>Gibt es hier in diesem Jahr Essen, und haben sie es bestellt, oder ist es ein Ort, wo man welches bekommt?</summary>
    private bool Versorgt(Abenteuergruppe g, Routenort o) => g.Nachschub.Contains(o.Nr) || IstOrt(o);
    private bool IstOrt(Routenort o) => Angabe.Doerfer == Doerfer.NurOrte && Angabe.Orte.Contains(o.Name);
    /// <summary>Orte, wohin man vorher Nachschub bestellen kann, weil es dort in dem Jahr eine Station oder Flüge gab.</summary>
    public static IEnumerable<Routenort> Bestellbar(Abenteuerkarte k, int jahr) => k.Orte.Where(o => o.Art is "depot" or "station" && o.GibtEs(jahr) && o.Km > 1 && o.Km < k.LaengeKm - 1).GroupBy(o => Math.Round(o.Km)).Select(x => x.OrderBy(o => o.Art == "depot" ? 0 : 1).First());

    /// <summary>Der nächste Ort mit Essen auf ihrem Weg, sonst das Ende des Wegs.</summary>
    private double NaechstesEssen(Abenteuergruppe g) { double ende = g.AufgebenBis ?? (g.Richtung > 0 ? Karte.LaengeKm : 0), best = ende; foreach (var o in Karte.Orte) if ((o.Km - g.Km) * g.Richtung > 1e-6 && (best - o.Km) * g.Richtung > 0 && Versorgt(g, o)) best = o.Km; return best; }
    private double TageBisEssen(Abenteuergruppe g) { double t = TageBis(g, NaechstesEssen(g)); return Angabe.Doerfer == Doerfer.JedeWoche ? Math.Min(t, Math.Max(1, U.R.DorfAlle - g.SeitDorf)) : t; }
    private double NaechsterBrunnen(Abenteuergruppe g)
    {
        double b = Angabe.BrunnenKm, k = g.Richtung > 0 ? (Math.Floor(g.Km / b + 1e-6) + 1) * b : (Math.Ceiling(g.Km / b - 1e-6) - 1) * b, ende = g.AufgebenBis ?? (g.Richtung > 0 ? Karte.LaengeKm : 0); foreach (var o in Karte.Orte) if ((o.Km - g.Km) * g.Richtung > 1e-6 && (k - o.Km) * g.Richtung > 0 && (IstOrt(o) || o.Art == "station" && o.GibtEs(Heute.Year))) k = o.Km; return g.Richtung > 0 ? Math.Min(k, ende) : Math.Max(k, ende);
    }
    /// <summary>So viele Tage reichen Essen und Wasser noch, wenn alle satt werden.</summary>
    public double EssenTage(Abenteuergruppe g) => g.Rationen * U.Lager.ReichtMal(Ueberleben(g)) / Math.Max(1, g.Lebende.Count());
    public double WasserTage(Abenteuergruppe g) => !Wueste ? 999 : g.Wasser / (U.R.WasserKg * Math.Max(1, g.Lebende.Count()));

    private double Reserve(Abenteuergruppe g) { var p = g.Von(g.Leiter).Jetzt(Morgen); return U.Planer.ReserveAnteil(Expeditionsplaner.Charakter(p), p.Wesen.Hat(Wesen.Stur)); }

    /// <summary>
    /// Packt Essen und Wasser bis zum nächsten Ort, an dem es wieder welches gibt, dazu die Reserve des Leiters (P68). Passt es nicht auf Schlitten oder Rücken, wird zuerst an der Reserve gespart.
    /// </summary>
    private void Packe(Abenteuergruppe g)
    {
        double res = Reserve(g); int n = g.Lebende.Count(); double reicht = U.Lager.ReichtMal(Ueberleben(g)); if (Wueste) FuelleWasser(g);
        // Mehr als 200 Tage nimmt niemand mit, sonst wächst die Last schneller, als der Weg kürzer wird
        double nach = NaechstesEssen(g); double Brauche(double r) { double f = g.Rationen; for (int i = 0; i < 12; i++) { g.Rationen = f; double t = TageBisEssen(g), neu = n * Math.Min(200, Math.Max(t * (1 + r), t + (r >= res ? U.R.ReserveTage : 1))) / reicht; if (Math.Abs(neu - f) < .25) break; f = (f + neu) / 2; } return Math.Ceiling(f * 2) / 2; }
        // So viel geht mit. Nur wo die ganze Etappe ohne Schnee ist, zählt der Rücken
        double Platz(double anteil) { double m = double.MaxValue; bool eis = Karte.Abschnitte.Any(a => a.Bis > Math.Min(g.Km, nach) && a.Von < Math.Max(g.Km, nach) && _boden[a.Nr].Eis); foreach (var a in Karte.Abschnitte) if (a.Bis > Math.Min(g.Km, nach) && a.Von < Math.Max(g.Km, nach) && _boden[a.Nr].Eis == eis) { double kann = 0; foreach (var l in Geher(g)) kann += KannTragen(l, a, Karte.Hoehe((a.Von + a.Bis) / 2)); m = Math.Min(m, kann); } return Math.Max(0, (m * anteil + g.Kamele * U.R.KamelKg - GepaeckKg(g) - g.Wasser) / U.Lager.RationKg); }
        double will = 0; foreach (double r in new[] { res, res / 2, .05 }) { g.Rationen = Math.Min(will == 0 ? n * 7 : will, n * 200); will = Brauche(r); if (will <= Platz(1)) break; } g.Rationen = Math.Min(will, Math.Max(Platz(U.Bw.LastHoechstens), n * 3));
    }
    private void FuelleWasser(Abenteuergruppe g) { g.KameleOhne = 0; g.Wasser = 0; double t = TageBis(g, NaechsterBrunnen(g)); g.Wasser = g.Lebende.Count() * U.R.WasserKg * Math.Ceiling(Math.Max(t * (1 + Reserve(g)), t + U.R.ReserveTage)); }
    /// <summary>So viele Kamele braucht es, damit die Leute nichts tragen (P344). Gerechnet wird mit der längsten Etappe.</summary>
    private int KameleFuer(Abenteuergruppe g)
    {
        double km = g.Km, best = 0; g.Kamele = 9999; for (int i = 0; i < 40 && g.Km < Karte.LaengeKm - 1; i++) { Packe(g); best = Math.Max(best, GepaeckKg(g) + g.Rationen * U.Lager.RationKg + g.Wasser); g.Km = Math.Max(g.Km + 1, NaechstesEssen(g)); } g.Km = km; return (int)Math.Ceiling(best / U.R.KamelKg - 1e-9);
    }

    private DateTime Morgen => Heute.ToDateTime(new TimeOnly(7, 0)); private DateTime Abends => Heute.ToDateTime(new TimeOnly(18, 0));
    private Abenteuerereignis Melde(Abenteuergruppe g, string was, IReadOnlyList<int>? leute = null, IReadOnlyList<object>? werte = null, double uhr = 8) { var e = Mitlage(Abenteuerereignis.Neu(was, Heute, uhr, g.Km, g.Nr, leute, werte), g); Ereignisse.Add(e); return e; }
    /// <summary>Was zu jedem Ereignis gehört, mit denselben Namen wie am Berg (TEXTWERTE Punkt 7).</summary>
    private Abenteuerereignis Mitlage(Abenteuerereignis e, Abenteuergruppe g)
    {
        int n = g.Lebende.Count(); e.Mit(("leute", n), ("tag", Heute.DayNumber - Beginn.DayNumber + 1), ("hoehe", Karte.Hoehe(g.Km)), ("essen_tage", n == 0 ? null : (int)Math.Floor(EssenTage(g))), ("funk", g.Funk), ("zelt", g.Zelte.Any(z => z != Geraetezustand.Kaputt)));
        if (e.Beteiligte.Count > 0 && g.Leute.FirstOrDefault(l => l.Nummer == e.Beteiligte[0]) is { } wer) Szenen.Lagewerte.Mensch(wer, e.Mit); return e;
    }
    /// <summary>Kann dieser kleine Verlust aus einem Text hier wirklich eintreten (TEXTWERTE Punkt 6)? Ausrüstung zum Klettern gibt es auf Abenteuern nicht.</summary>
    public bool KannVerlieren(int gruppe, int wer, string was) => Gruppen[gruppe] is var g && g.Leute.FirstOrDefault(l => l.Nummer == wer) is { Lebt: true } m && (was == "essen" ? g.Rationen > Bergtour.Mahlzeit * 2 : was == Teil.Handschuh ? !m.Koerper.HandschuhWeg : was == Teil.Brille && !m.Koerper.BrilleWeg);
    internal void Verliert(int gruppe, int wer, string was) { if (!KannVerlieren(gruppe, wer, was)) return; if (was == "essen") Gruppen[gruppe].Rationen -= Bergtour.Mahlzeit; else Kleinkram.Nimm(Gruppen[gruppe].Von(wer).Geher, was); }

    /// <summary>So viele Tagesrationen haben sie bisher mehr gekauft, als für die Fahrt geplant war. Null, wenn niemand abrechnet, etwa außerhalb der Karriere (NACHSCHUB).</summary>
    public double? EssenMehr { get; set; }

    /// <summary>Was sie einpacken würden, gerechnet vor der Tour (S8.2). Die Körper sind ausgeruht, gewürfelt wird nichts, und niemand geht los.</summary>
    public Abenteuergruppe Packvorschlag(IReadOnlyList<Mitglied> leute, int leiter, IEnumerable<int> nachschub, int? kamele, double? rationen, bool funk)
    {
        var g = new Abenteuergruppe { Leiter = leiter, Funk = funk, Medizin = U.R.MedizinJePerson * leute.Count }; g.Leute.AddRange(leute); foreach (int nr in nachschub) g.Nachschub.Add(nr); if (Wueste) g.Kamele = kamele ?? KameleFuer(g); Packe(g); if (rationen is { } ra) g.Rationen = ra; return g;
    }
    /// <summary>Packt Essen für so viele Tage ein.</summary>
    public void TeileEssenEin(Abenteuergruppe g, double tage) => g.Rationen = tage * g.Lebende.Count() / U.Lager.ReichtMal(Ueberleben(g));
    /// <summary>So viele Tage sind es bis zum nächsten Essen, am Start also, wie weit das Eingepackte reichen muss.</summary>
    /// <summary>Reicht, was eingepackt ist, bis zum nächsten Essen und Wasser? 0 ja, 1 nur mit halben Rationen, 2 nein. Dieselbe Rechnung wie jeden Morgen unterwegs (FIX-13, Fund 99).</summary>
    public int ReichtNicht(Abenteuergruppe g) => Knapp(g);
    public double BisZumEssen(Abenteuergruppe g) => TageBisEssen(g);
    /// <summary>Der nächste Ort mit Essen auf ihrem Weg, sonst das Ende.</summary>
    public double EssenBeiKm(Abenteuergruppe g) => NaechstesEssen(g);
    public double WasserBeiKm(Abenteuergruppe g) => NaechsterBrunnen(g);
    /// <summary>Wie voll sie auf dem schwersten Stück bis zum nächsten Essen beladen sind, 1 heißt voll. Mehr geht nur, indem sie das Stück mehrmals gehen.</summary>
    public double Beladen(Abenteuergruppe g) { double nach = NaechstesEssen(g), a = 0; foreach (var x in Karte.Abschnitte) if (x.Bis > Math.Min(g.Km, nach) && x.Von < Math.Max(g.Km, nach)) a = Math.Max(a, Anteil(g, x, Karte.Hoehe((x.Von + x.Bis) / 2))); return a; }
    /// <summary>So weit kommen sie heute etwa, wenn nichts dazwischenkommt.</summary>
    public double Tagesziel(Abenteuergruppe g)
    {
        if (!Geher(g).Any()) return g.Km; double ziel = g.WasserBis ?? g.AufgebenBis ?? (g.Richtung > 0 ? Karte.LaengeKm : 0), km = g.Km, tag = 1; for (int i = 0; i < 50 && tag > 1e-6 && (ziel - km) * g.Richtung > 1e-6; i++)
        {
            var a = Karte.AbschnittBei(g.Richtung > 0 ? km : Math.Max(0, km - 1e-6)); double hoehe = Karte.Hoehe(km), an = Anteil(g, a, hoehe), jeTag = StundenAmTag(g, a, hoehe, an) / StundenJeKm(g, a, hoehe, g.Richtung, an, null, Heutiges(g) is { NurRegen: false } w ? U.Bw.WindGehen(w.Tags.Wind) : 1), ende = g.Richtung > 0 ? Math.Min(ziel, a.Bis) : Math.Max(ziel, a.Von), weit = Math.Min(Math.Abs(ende - km), jeTag * tag); if (weit < 1e-6) weit = Math.Min(jeTag * tag, .01); km += g.Richtung * weit; tag -= weit / jeTag;
        }
        return Math.Clamp(km, 0, Karte.LaengeKm);
    }

    // ---- Losgehen ---------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Eine Gruppe geht am Start los.</summary>
    /// <param name="nachschub">Orte aus <see cref="Bestellbar"/>, wohin sie Nachschub bestellt haben.</param>
    /// <param name="kamele">null nimmt so viele, wie der Leiter braucht. Nur in der Wüste.</param>
    /// <param name="rationen">null packt der Leiter.</param>
    public Abenteuergruppe Beginne(IReadOnlyList<Mitglied> leute, int leiter, IEnumerable<int> nachschub, int? kamele = null, double? rationen = null, bool funk = true)
    {
        if (leute.Count == 0 || leute.All(l => l.Nummer != leiter)) throw new ArgumentException("Niemand geht oder leitet", nameof(leute)); if (kamele > 0 && !Wueste) throw new ArgumentException("Kamele gibt es nur in der Wüste", nameof(kamele)); var g = new Abenteuergruppe { Nr = Gruppen.Count, Leiter = leiter, Funk = funk, Medizin = U.R.MedizinJePerson * leute.Count, Morgens = true }; g.Leute.AddRange(leute);
        foreach (int nr in nachschub) { if (Bestellbar(Karte, Heute.Year).All(o => o.Nr != nr)) throw new ArgumentException("Dorthin kann man in diesem Jahr nichts bestellen", nameof(nachschub)); g.Nachschub.Add(nr); } for (int i = 0; i < (leute.Count + 1) / 2; i++) g.Zelte.Add(Geraetezustand.Gut);
        foreach (var l in leute) U.K.BeginneTour(l.Koerper, _w, Heute, Karte.Hoehe(0)); _bez?.Verbinde(leute); if (Wueste) g.Kamele = kamele ?? KameleFuer(g); Packe(g); if (rationen is { } ra) g.Rationen = ra; Gruppen.Add(g); Losgegangen += leute.Count; Melde(g, "abenteuer.los", null, new object[] { 0, Math.Round(Karte.LaengeKm) }, U.R.LosUm); return g;
    }
}
