using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Wie viele Lager (P174, P182).</summary>
public enum Lagerzahl : byte { Wenige, Normal, Viele }
/// <summary>Reserve bei Essen, Sauerstoff und Material (P176, P182).</summary>
public enum Reserve : byte { Knapp, Normal, MitSpielraum }

/// <summary>Ein Platz auf der Route, so wie der Leiter ihn kennt oder glaubt.</summary>
/// <param name="Wert">0 Sitzbiwak bis 3 guter Platz.</param>
/// <param name="Sicher">Der Leiter hält ihn für sicher. Einen Lawinenhang nimmt er nie absichtlich.</param>
/// <param name="StufeMoeglich">In Schnee oder Eis lässt sich eine Stufe graben.</param>
/// <param name="Steil">Von hier an wird es steil, das nächste Feld hat Wert 3 oder mehr.</param>
public readonly record struct Platzangebot(int Feld, double Hoehe, int Wert, bool Sicher, bool StufeMoeglich = false, bool Steil = false);

/// <summary>Ein geplantes Lager. <paramref name="Eng"/> heißt nur ein kleines Zelt oder eine gegrabene Stufe.</summary>
public readonly record struct Geplant(int Platz, double Stunden, bool Eng);

/// <summary>Was in einem Lager liegen muss, mit Reserve. <paramref name="Durch"/> ist dazu alles, was von hier noch weiter hinauf soll.</summary>
public sealed record Lagerbedarf(int Leute, double Rationen, double MaterialKg, double Flaschen, double Kg, double Durch);

/// <summary>
/// Der Planer für Lager, Vorräte und Packliste (P98, P140, P174, P176, P182). Er schätzt nichts selbst, Zeiten und Plätze bekommt er von dem, der plant.
/// Die Tage einer Expedition rechnet das Leiten (S4.2).
/// </summary>
public sealed class Lagerplaner
{
    public Lagerregeln Regeln { get; }
    public Packliste Packliste { get; }
    private readonly double[] _abstand, _reserve;
    private readonly double _hoechstens, _reichtNicht, _gipfeltag, _gipfelNah, _gipfelkraft, _gipfelkraftLeicht, _gipfeltagNotfalls, _stur, _laenger, _laengerVorsichtig;
    private readonly int _steilAb;
    private readonly (int Leute, double Tage) _unter;
    private readonly (double Anteil, double Tage, double Kg) _gross;
    private readonly (double Anteil, int Von, int Bis, double Tage, double Kg, double Flaschen) _darueber;
    /// <summary>So lang darf ein Gipfeltag hin und zurück höchstens sein, wenn es nicht anders geht.</summary>
    public double GipfeltagNotfalls => _gipfeltagNotfalls;
    private readonly (double Tage, double Kg, double JeMann, double Helfer, int Leute, int AbTeam) _letztes;
    private readonly Tabelle _irrtum;

    public Lagerplaner(Datenbestand daten, Lagerregeln regeln) : this(name => daten[name], regeln) { }

    public Lagerplaner(Func<string, JsonElement> daten, Lagerregeln regeln)
    {
        Regeln = regeln;
        Packliste = new Packliste(new Ausruestung(daten("ausruestung")), daten("lager"));
        var d = daten("lager").GetProperty("planer");
        static double Z(JsonElement o, string n) => o.GetProperty(n).GetDouble();
        _abstand = Enum.GetNames<Lagerzahl>().Select(n => Z(d.GetProperty("abstand_stunden"), n)).ToArray();
        _reserve = Enum.GetNames<Reserve>().Select(n => Z(d.GetProperty("reserve"), n)).ToArray();
        NotfallsGefahr = d.GetProperty("notfalls_gefahr_bis").EnumerateArray().Select(x => x.GetDouble()).ToArray(); _hoechstens = Z(d, "hoechstens_stunden"); _reichtNicht = Z(d, "reicht_nicht_unter"); _gipfeltag = Z(d, "gipfeltag_stunden"); _gipfelNah = Z(d, "gipfel_naeher_nie_stunden"); _gipfelkraft = Z(d, "gipfelkraft_hoechstens"); _gipfelkraftLeicht = Z(d, "gipfelkraft_ohne_weiteres_lager"); _gipfeltagNotfalls = Z(d, "gipfeltag_notfalls_stunden"); _stur = Z(d, "stur_mal"); _laenger = Z(d, "mehr_lager_wenn_hoechstens_laenger"); _laengerVorsichtig = Z(d, "vorsichtig_hoechstens_laenger"); _steilAb = d.GetProperty("grosses_lager_ab_wert").GetInt32();
        var u = d.GetProperty("unter"); _unter = (u.GetProperty("leute_hoechstens").GetInt32(), Z(u, "tage"));
        var g = d.GetProperty("gross"); _gross = (Z(g, "anteil"), Z(g, "tage"), Z(g, "kg"));
        var o = d.GetProperty("darueber"); _darueber = (Z(o, "anteil"), o.GetProperty("leute")[0].GetInt32(), o.GetProperty("leute")[1].GetInt32(), Z(o, "tage"), Z(o, "seile_kg"), Z(o, "flaschen"));
        var l = d.GetProperty("letztes"); _letztes = (Z(l, "tage"), Z(l, "kg"), Z(l, "flaschen_je_gipfelmann"), Z(l, "flaschen_helfer"), l.GetProperty("helfer").GetInt32(), l.GetProperty("helfer_ab_team").GetInt32());
        _irrtum = new Tabelle(daten("wenn_es_schiefgeht").GetProperty("irrtum_fuehrung"));
    }

    /// <summary>So gefährlich darf ein Lagerplatz notfalls sein, wenn es am ganzen Berg keine Reihe sicherer Plätze gibt. Der Reihe nach, bis es geht.</summary>
    public IReadOnlyList<double> NotfallsGefahr { get; }
    /// <summary>Ab diesem Feldwert ist es steil.</summary>
    public int SteilAb => _steilAb;

    // ---- Reserve und Irrtum (P68) ------------------------------------------------------------------------------------------------------------

    /// <summary>Mutige planen 10 % mehr ein, normale 30, vorsichtige 50. Sture rechnen überall mit der halben Reserve.</summary>
    public double ReserveAnteil(Reserve r, bool stur = false) => _reserve[(int)r] * (stur ? _stur : 1);
    public static Reserve NachCharakter(bool waghalsig, bool vorsichtig) => waghalsig ? Reserve.Knapp : vorsichtig ? Reserve.MitSpielraum : Reserve.Normal;

    /// <summary>Wie weit sich ein Leiter bei Tagen verschätzt, mal dem wahren Wert. <paramref name="zufall"/> geht von -1 bis 1. Wer selbst einteilt, sieht die Fakten.</summary>
    public double Irrtum(double fuehrung, double zufall) => Math.Exp(zufall * _irrtum[fuehrung]);

    // ---- Lager aussuchen (P98, Schritt 1) ----------------------------------------------------------------------------------------------------

    /// <summary>
    /// Wo die Gipfelgruppe ihr Zelt über dem letzten festen Lager aufstellt: gar nicht, einmal oder zweimal, so dass vom Gipfeltag am meisten Kraft übrig bleibt. Jede Etappe kostet, und ganz oben bringt eine Nacht fast nichts zurück (EICHEN-C).
    /// ANNAHME: Ein Zelt mehr muss mindestens 5 Energie bringen, und keine Etappe dauert länger als neun Stunden.
    /// </summary>
    /// <returns>null, wenn der Gipfeltag überall zu lang wäre.</returns>
    private const double LohntAb = 250;
    private List<Geplant>? Angriff(IReadOnlyList<Platzangebot> plaetze, int hier, Func<int, int, double> stunden, Func<int, double> gipfelUndZurueck, Func<int, double> gipfelKraft, Angriffsblick a)
    {
        const double jeLager = 5, voll = 95; List<Geplant>? beste = null; double wert = double.NegativeInfinity; var moeglich = Enumerable.Range(hier + 1, plaetze.Count - hier - 1).Where(i => plaetze[i].Sicher && (plaetze[i].Wert >= 2 || plaetze[i].StufeMoeglich) && plaetze[i].Hoehe > plaetze[hier].Hoehe + MindestensHoeher && gipfelUndZurueck(i) >= _gipfelNah).ToArray();
        void Pruefe(double kraft, int letztes, params int[] lager) { if (gipfelUndZurueck(letztes) > _gipfeltagNotfalls) return; double w = kraft - gipfelKraft(letztes) - jeLager * lager.Length; if (w > wert) { wert = w; int von = hier; beste = lager.Select(p => { var g = new Geplant(p, stunden(von, p), plaetze[p].Wert < 3); von = p; return g; }).ToList(); } }
        double Danach(double kraft, int von, int bis) { double k = kraft - a.Kostet(von, bis); return k < 20 ? -1 : Math.Min(voll, k + a.Nacht(plaetze[bis].Hoehe)); }
        Pruefe(voll, hier); foreach (int p in moeglich) { if (stunden(hier, p) > _hoechstens) break; double k = Danach(voll, hier, p); if (k < 0) continue; Pruefe(k, p, p); foreach (int q in moeglich) if (plaetze[q].Hoehe > plaetze[p].Hoehe + MindestensHoeher) { if (stunden(p, q) > _hoechstens) break; double k2 = Danach(k, p, q); if (k2 >= 0) Pruefe(k2, q, p, q); } }
        return beste;
    }
    /// <summary>Was der Planer über den Teil weiß, auf dem das Zelt mitgeht.</summary>
    /// <param name="FestBis">Bis zu dieser Höhe stehen die Lager vorher.</param>
    /// <param name="Kostet">Energie von Platz zu Platz mit Zelt und Essen, ohne Fixseile.</param>
    /// <param name="Nacht">Was eine Nacht samt Nachmittag dort zurückbringt.</param>
    public sealed record Angriffsblick(double FestBis, Func<int, int, double> Kostet, Func<double, double> Nacht);

    /// <summary>
    /// Geht die Plätze vom Basislager nach oben durch. Platz 0 ist das Basislager, der Gipfel gehört nicht dazu. Gibt die Lager, null wenn es keinen Weg mit Schlafplätzen gibt.
    /// </summary>
    /// <param name="stunden">Wie lange der Langsamste mit halber Last von Platz zu Platz braucht (P96).</param>
    /// <param name="gipfelUndZurueck">Stunden von diesem Platz zum Gipfel und wieder hierher.</param>
    /// <param name="anEinemTag">Kommen die Träger mit Last an einem Tag zu diesem Platz und zurück ins Basislager? Danach richtet sich Lager 1, denn dorthin geht jede Last. Ohne Angabe zählt es nicht.</param>
    /// <summary>ANNAHME: Ein Lager weniger als so viele Meter über dem vorigen lohnt sich nicht, dann lieber eines, zu dem die Lasten in zwei Tagen kommen.</summary>
    private const double MindestensHoeher = 250;
    public List<Geplant>? WaehleLager(IReadOnlyList<Platzangebot> plaetze, Func<int, int, double> stunden, Func<int, double> gipfelUndZurueck, Lagerzahl zahl = Lagerzahl.Normal, Func<int, int, bool>? anEinemTag = null, Func<int, double>? gipfelKraft = null, Angriffsblick? angriff = null, double? gipfeltag = null)
    {
        // Reicht von hier die Kraft für Gipfel und Rückweg, mit etwas übrig? Ohne Flasche ist das ganz oben die engere Grenze als die 16 Stunden (EICHEN-C)
        bool Reicht(int i) => gipfelUndZurueck(i) <= (gipfeltag ?? _gipfeltag) && (gipfelKraft is null || gipfelKraft(i) <= _gipfelkraft && (angriff is null || gipfelKraft(i) <= _gipfelkraftLeicht));
        double normal = _abstand[(int)zahl];
        var l = new List<Geplant>();
        int hier = 0;
        while (!Reicht(hier))
        {
            // So kurz unter dem Gipfel baut niemand mehr ein Lager. Bringt keins darunter etwas, wird der Gipfeltag eben länger (EICHEN-C)
            bool ZuNah(int i) => gipfelUndZurueck(i) < (gipfeltag is { } wand ? wand / 12 : _gipfelNah);          // in einer großen Wand lohnt sich auch ein Band knapp unter dem Rand
            int weit = hier, gut = -1, eng = -1;          // höchster Platz überhaupt, höchster guter, höchster enger
            int gutWeit = -1, engWeit = -1;                // höchster guter und höchster enger bis neun Stunden
            int ab = hier; bool tag = anEinemTag is not null && Enumerable.Range(hier + 1, plaetze.Count - hier - 1).TakeWhile(i => stunden(ab, i) <= Math.Max(_hoechstens, normal)).Any(i => plaetze[i].Hoehe > plaetze[ab].Hoehe + MindestensHoeher && plaetze[i].Sicher && (plaetze[i].Wert >= 2 || plaetze[i].StufeMoeglich) && anEinemTag(ab, i));
            for (int i = hier + 1; i < plaetze.Count; i++)
            {
                double t = stunden(hier, i);
                if (t > Math.Max(_hoechstens, normal)) break;
                if (tag && !anEinemTag!(hier, i)) break;
                if (ZuNah(i)) break;
                if (angriff is not null && plaetze[i].Hoehe > angriff.FestBis && new[] { gut, eng, gutWeit, engWeit }.Any(j => j >= 0 && plaetze[j].Hoehe >= plaetze[hier].Hoehe + LohntAb)) break;          // erst die festen Lager so hoch wie möglich
                bool nah = t <= normal, istGut = plaetze[i].Sicher && plaetze[i].Wert >= 3;
                if (nah) weit = i;
                if (istGut) { gutWeit = i; if (nah) gut = i; }
                if (nah && plaetze[i].Sicher && (plaetze[i].Wert == 2 || plaetze[i].StufeMoeglich)) eng = i;
                if (plaetze[i].Sicher && (plaetze[i].Wert == 2 || plaetze[i].StufeMoeglich)) engWeit = i;
            }
            double kaeme = plaetze[weit].Hoehe - plaetze[hier].Hoehe;
            if (gut < 0 || plaetze[gut].Hoehe - plaetze[hier].Hoehe < _reichtNicht * kaeme) gut = gutWeit >= 0 ? gutWeit : gut;
            // Ein guter Platz gleich nebenan bringt nichts, dann lieber ein enger weiter oben (EICHEN-C)
            if (gut >= 0 && plaetze[gut].Hoehe - plaetze[hier].Hoehe < MindestensHoeher && Math.Max(eng, engWeit) is >= 0 and var besser && plaetze[besser].Hoehe >= plaetze[gut].Hoehe + MindestensHoeher) { gut = -1; if (eng < 0) eng = engWeit; }
            // Für Lager 1 gilt dieselbe Regel auch bei engen Plätzen, sonst stünde es noch unter dem Eisbruch
            if (tag && gut < 0 && engWeit >= 0 && (eng < 0 || plaetze[eng].Hoehe - plaetze[hier].Hoehe < _reichtNicht * (plaetze[engWeit].Hoehe - plaetze[hier].Hoehe))) eng = engWeit;
            // Der Mindestabstand gilt auch für enge Plätze: Liegt der nächste kaum höher, nimmt er einen weiter oben, solange er an einem Tag zu erreichen ist (EICHEN-N Punkt 8)
            if (gut < 0 && eng >= 0 && plaetze[eng].Hoehe - plaetze[hier].Hoehe < MindestensHoeher && engWeit >= 0 && plaetze[engWeit].Hoehe - plaetze[hier].Hoehe >= MindestensHoeher) eng = engWeit;
            int wahl = gut >= 0 ? gut : eng;
            // Ab hier nimmt die Gipfelgruppe ihr Zelt mit: Der ganze Angriff zählt, nicht die einzelne Etappe
            if (angriff is not null && gipfelKraft is not null && l.Count > 0 && (wahl < 0 || plaetze[wahl].Hoehe > angriff.FestBis)) { if (Angriff(plaetze, hier, stunden, gipfelUndZurueck, gipfelKraft, angriff) is not { } oben) return null; SchautZurueck(); l.AddRange(oben); return l; }
            if (wahl < 0) { if (l.Count > 0 && gipfelUndZurueck(hier) <= _gipfeltagNotfalls) break; return null; }
            l.Add(new Geplant(wahl, stunden(hier, wahl), gut < 0));
            hier = wahl;
        }
        SchautZurueck(); return l;

        // Steht ein Lager fest, sieht er noch einmal auf das darunter: Kommt man auch von dem davor an einem Tag mit Last bis hierher, oder liegt das mittlere kaum höher als das davor, braucht es das mittlere nicht (EICHEN-N Punkt 8)
        void SchautZurueck()
        {
            for (int i = l.Count - 2; i >= 0; i--)
            {
                int davor = i == 0 ? 0 : l[i - 1].Platz, danach = l[i + 1].Platz; double t = stunden(davor, danach); if (i == 0 && anEinemTag is not null && anEinemTag(0, l[0].Platz) && !anEinemTag(0, danach)) continue;
                if (t <= normal || plaetze[l[i].Platz].Hoehe - plaetze[davor].Hoehe < MindestensHoeher && t <= _hoechstens) { l[i + 1] = l[i + 1] with { Stunden = t }; l.RemoveAt(i); }
            }
        }
    }

    /// <summary>
    /// Welcher Plan es wird (FIX-17, ändert P174): so wenige Lager wie nötig, denn jedes ist Arbeit. Nötig ist, was das Team braucht, um höchstens ein Zehntel länger zu brauchen als mit dem schnellsten Plan.
    /// Mutige nehmen gleich die wenigsten, auch wenn es länger dauert. Vorsichtige bauen mehr und lassen sich dafür ein Viertel mehr Zeit.
    /// </summary>
    /// <param name="tage">Zahl der Lager und geschätzte Tage je Plan.</param>
    public int WaehlePlan(IReadOnlyList<(int Lager, double Tage)> tage, Reserve charakter)
    {
        int wahl = 0;
        if (charakter == Reserve.Knapp) { for (int i = 1; i < tage.Count; i++) if (tage[i].Lager < tage[wahl].Lager) wahl = i; return wahl; }
        double grenze = tage.Min(t => t.Tage) * (1 + (charakter == Reserve.MitSpielraum ? _laengerVorsichtig : _laenger)) + 1e-9;
        wahl = -1;
        for (int i = 0; i < tage.Count; i++) if (tage[i].Tage <= grenze && (wahl < 0 || (charakter == Reserve.MitSpielraum ? tage[i].Lager > tage[wahl].Lager : tage[i].Lager < tage[wahl].Lager))) wahl = i;
        return wahl;
    }

    /// <summary>Das große Lager: das letzte gute, bevor es steil wird (P98, Schritt 2). Gibt die Stelle in der Liste der Lager.</summary>
    public int GrossesLager(IReadOnlyList<Geplant> lager, IReadOnlyList<Platzangebot> plaetze)
    {
        int steil = plaetze.Count;
        for (int i = 0; i < plaetze.Count; i++) if (plaetze[i].Steil) { steil = i; break; }
        int r = 0;
        for (int i = 0; i < lager.Count; i++) if (lager[i].Platz <= steil && !lager[i].Eng) r = i;
        return r;
    }

    // ---- Was wo liegen muss (P98, Schritt 2) --------------------------------------------------------------------------------------------------

    /// <summary>Bedarf je Lager, von unten nach oben.</summary>
    /// <param name="gross">Stelle des großen Lagers, siehe <see cref="GrossesLager"/>.</param>
    /// <param name="gipfelgruppe">Leute in einer Gipfelgruppe (P237).</param>
    /// <param name="gipfelleute">Alle, die zum Gipfel sollen, über alle Gruppen. Danach richten sich die Flaschen.</param>
    /// <param name="luft">Gehen von den Gipfelleuten nicht alle mit Flasche: wie viele mit und wie viele ohne. Wer ohne geht, bekommt eine für den Notfall (P176, EICHEN-P).</param>
    public Lagerbedarf[] Bedarf(int lager, int gross, int team, int gipfelgruppe, int gipfelleute, bool flaschen, double reserve, double flascheKg, bool zusammen = false, (int Mit, int Ohne)? luft = null)
    {
        double mal = 1 + reserve;
        int helfer = team >= _letztes.AbTeam ? _letztes.Leute : 0;
        var r = new Lagerbedarf[lager];
        double durch = 0;
        for (int i = lager - 1; i >= 0; i--)
        {
            int leute; double tage, kg, fl;
            if (i == gross) { leute = Math.Min(team, Math.Max(gipfelleute + 2, (int)Math.Round(team * _gross.Anteil, MidpointRounding.ToEven))); tage = _gross.Tage; kg = _gross.Kg; fl = 0; }
            else if (i == lager - 1) { leute = gipfelgruppe + helfer; tage = _letztes.Tage; kg = _letztes.Kg; fl = luft is { } w ? w.Mit * _letztes.JeMann + w.Ohne + (helfer > 0 ? _letztes.Helfer : 0) : gipfelleute * _letztes.JeMann + (helfer > 0 ? _letztes.Helfer : 0); }
            else if (i < gross) { leute = Math.Min(team, _unter.Leute); tage = _unter.Tage; kg = 0; fl = 0; }
            else { leute = Math.Min(_darueber.Bis, Math.Max(_darueber.Von, (int)(team * _darueber.Anteil))); tage = _darueber.Tage; kg = _darueber.Kg; fl = _darueber.Flaschen; }
            if (zusammen) leute = Math.Max(leute, team);          // ein kleines Team schläft überall gemeinsam
            if (!flaschen) fl = 0;
            double rationen = leute * tage * mal, material = (leute * Regeln.SchlafplatzKg + kg) * mal, flasche = fl * mal;
            double gewicht = rationen * Regeln.RationKg + material + flasche * flascheKg;
            r[i] = new Lagerbedarf(leute, rationen, material, flasche, gewicht, durch);
            durch += gewicht;
        }
        return r;
    }

    /// <summary>Flaschen für die ganze Tour (P176): Personen mal Stunden beim Steigen und Nächte, dazu die Reserve. Wer ohne gehen will, bekommt eine für den Notfall.</summary>
    public int Flaschen(double steigstunden, double naechte, double reserve, int ohneFlasche = 0) =>
        (int)Math.Round((steigstunden * Sauerstoff.JeStundeGehen + naechte * 8 * Sauerstoff.JeStundeSchlaf) / Sauerstoff.Voll * (1 + reserve), MidpointRounding.ToEven) + ohneFlasche;

    /// <summary>Tagesrationen für eine Tour, aufgerundet auf halbe.</summary>
    /// <param name="ueberleben">Von dem, der es am besten kann. Dann reicht weniger (Konzept, "Vorräte einteilen").</param>
    public double Rationen(int leute, double tage, double reserve, double ueberleben = 0) => Math.Ceiling(Regeln.Verbrauch(leute, tage, 1 + reserve, ueberleben) * 2 - 1e-9) / 2;

    // ---- Gruppen ohne Chef (P182) ---------------------------------------------------------------------------------------------------------------

    private const int FuehrungMindestens = 3, AnfuehrerAb = 4;
    private const double Vorsprung = 15;

    /// <summary>Wer die Tour vorgeschlagen hat, plant. Hat er keine Lust, Führung unter 3 oder ist er verantwortungslos, macht es der mit der besten Führung.</summary>
    public static int WerPlant(IReadOnlyList<Kletterer> gruppe, int idee, bool hatLust, bool verantwortungslos)
    {
        if (hatLust && gruppe[idee][Faehigkeit.Fuehrung] >= FuehrungMindestens && !verantwortungslos) return idee;
        return Beste(gruppe, Faehigkeit.Fuehrung, Enumerable.Range(0, gruppe.Count));
    }

    /// <summary>Wer sich um Route, Wetter und Packen kümmert. Zu zweit macht man alles zusammen, dann null.</summary>
    public static (int Route, int Wetter, int Packen)? Aufgaben(IReadOnlyList<Kletterer> gruppe)
    {
        if (gruppe.Count <= 2) return null;
        var frei = Enumerable.Range(0, gruppe.Count).ToList();
        int Hole(Faehigkeit f) { int i = Beste(gruppe, f, frei); frei.Remove(i); return i; }
        return (Hole(Faehigkeit.Orientierung), Hole(Faehigkeit.Risiko), Hole(Faehigkeit.Ueberleben));
    }

    private static int Beste(IReadOnlyList<Kletterer> g, Faehigkeit f, IEnumerable<int> wer)
    {
        int b = -1;
        foreach (int i in wer) if (b < 0 || g[i][f] > g[b][f]) b = i;
        return b;
    }

    /// <summary>Ab vier Leuten gibt es einen Anführer, wenn einer deutlich vorne liegt. Es zählen 10 je Punkt Führung und das Vertrauen der anderen. Sonst -1.</summary>
    /// <param name="vertrauen">Wie sehr der Erste dem Zweiten vertraut, 0 bis 100.</param>
    public static int Anfuehrer(IReadOnlyList<Kletterer> gruppe, Func<int, int, double> vertrauen)
    {
        if (gruppe.Count < AnfuehrerAb) return -1;
        double erster = double.MinValue, zweiter = double.MinValue; int wer = -1;
        for (int i = 0; i < gruppe.Count; i++)
        {
            double s = 0;
            for (int j = 0; j < gruppe.Count; j++) if (j != i) s += vertrauen(j, i);
            double w = 10 * gruppe[i][Faehigkeit.Fuehrung] + s / (gruppe.Count - 1);
            if (w > erster) { zweiter = erster; erster = w; wer = i; } else if (w > zweiter) zweiter = w;
        }
        return erster - zweiter >= Vorsprung ? wer : -1;
    }
}

/// <summary>Schlüssel der Texte zu Lagern, jeweils in der Reihenfolge der Aufzählung.</summary>
public static class Lagertexte
{
    private static readonly string[] Unterkuenfte =
    {
        "lager.unterkunft_im_seil", "lager.unterkunft_ohne_schutz", "lager.unterkunft_windmauer", "lager.unterkunft_biwaksack", "lager.unterkunft_haengematte", "lager.unterkunft_portaledge",
        "lager.unterkunft_portaledge_sturm", "lager.unterkunft_schneehoehle", "lager.unterkunft_zelt", "lager.unterkunft_huette",
    };
    private static readonly string[] Plaetze = { "lager.platz_geschuetzt", "lager.platz_normal", "lager.platz_ausgesetzt" };
    private static readonly string[] Zustaende = { "lager.zelt_gut", "lager.zelt_angeschlagen", "lager.zelt_kaputt" };
    private static readonly string[] Zahlen = { "lager.zahl_wenige", "lager.zahl_normal", "lager.zahl_viele" };
    private static readonly string[] Reserven = { "lager.reserve_knapp", "lager.reserve_normal", "lager.reserve_mit_spielraum" };

    /// <summary>Die Schneehöhle ist nichts geworden, die Zeit ist weg.</summary>
    public const string SchneehoehleMisslungen = "lager.schneehoehle_misslungen";

    public static string Schluessel(Unterkunft u) => Unterkuenfte[(int)u];
    public static string Schluessel(Windschutz w) => Plaetze[(int)w];
    public static string Schluessel(Bewegung.Geraetezustand z) => Zustaende[(int)z];
    public static string Schluessel(Lagerzahl z) => Zahlen[(int)z];
    public static string Schluessel(Reserve r) => Reserven[(int)r];
}
