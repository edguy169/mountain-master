using System.Text.Json;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was noch da ist, wenn etwas schiefgeht (P178).</summary>
/// <param name="Tage">Bis Saisonende, Genehmigung oder das Essen vorbei ist, das Kürzeste zählt.</param>
public readonly record struct Vorrat(double Tage, int Leute = 0, int Traeger = 0, double Flaschen = 0, double Geld = 0);

/// <summary>Was ein Ausweg ist, vom ehrgeizigsten zum kleinsten.</summary>
public enum Auswegart : byte { WieGeplant, Reparieren, WenigerLager, AndereRoute, NachschubHolen, NurEinGipfelteam, Abwarten, Schluss }

/// <summary>Ein Ausweg und was er kostet. Die Zahlen füllt der Planer.</summary>
/// <param name="Gefahr">Wie gefährlich er dem Leiter vorkommt, 0 bis 100.</param>
/// <param name="BringtTage">Nachschub verlängert die Zeit.</param>
public sealed record Ausweg(Auswegart Art, double Tage, double Gefahr, int Leute = 2, int Traeger = 0, double Flaschen = 0, double Geld = 0, double BringtTage = 0, bool AndereRoute = false);

public enum Hinderungsgrund : byte { ZuStarr, Zeit, Leute, Sauerstoff, Geld, ZuGefaehrlich }

/// <summary>Wie gern jemand die Route wechselt (P183).</summary>
public enum Routenwechsel : byte { Gern, Notfalls, Zuletzt }

public enum Todesgrund : byte { Route, Fehler, Krankheit }
public enum NachTodAntwort : byte { MachtWeiter, BleibtUnten, GehtHeim }
public enum Geldweg : byte { ZahltSelbst, SchicktHochtraegerHeim, Schluss }
public enum Schutz : byte { Zelt, Biwak, Nichts }
public enum Bergegelaende : byte { Flach, Schnee, Steil }
public enum VonAussen : byte { SchaffenEsSelbst, UeberAchttausend, ZuWenigLeute, DauertZuLange }

/// <summary>
/// Wenn auf einer Tour etwas schiefgeht (P178, Vorlage krise.py). Jede Krise läuft gleich: Auswege sammeln, der Reihe nach prüfen, dann das Team fragen. Die Zahlen stehen in daten/wenn_es_schiefgeht.json.
/// </summary>
public sealed class Krisenregeln
{
    private readonly Entscheidung _e;
    private readonly double _waghalsig, _normal, _vorsichtig, _stur, _verpasst, _tageDanach, _zeltEssen, _gehen, _ueber7000, _bote, _pause, _pauseEng, _pauseMehr, _unglueck, _mehrTote, _toteMax, _traegerLohn, _weiterAb, _untenAb, _traegerWeg;
    private readonly Tabelle _irrtum;
    private readonly (double Bis, double Tage)[][] _haelt;
    private readonly double[] _helfer, _ursache, _naehe;
    private readonly Dictionary<Wesen, double> _trauer;
    public double MehrLohn { get; }
    public double UnglueckZaehltTage { get; }

    public Krisenregeln(JsonElement d, Entscheidung e)
    {
        _e = e; static double Z(JsonElement x, string n) => x.GetProperty(n).GetDouble();
        var a = d.GetProperty("reserve"); _waghalsig = Z(a, "waghalsig"); _normal = Z(a, "normal"); _vorsichtig = Z(a, "vorsichtig"); _stur = Z(d, "stur_rechnet_mit_reserve_mal");
        var ir = d.GetProperty("irrtum_fuehrung").EnumerateObject().Select(p => (X: double.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), Y: p.Value.GetDouble())).OrderBy(p => p.X).ToArray(); _irrtum = new Tabelle(ir.Select(p => p.X).ToArray(), ir.Select(p => p.Y).ToArray());
        a = d.GetProperty("ueberfaellig"); _verpasst = Z(a, "mit_funk_verpasste_meldungen"); _tageDanach = Z(a, "ohne_funk_tage_nach_verabredung");
        a = d.GetProperty("haelt_durch_tage"); _haelt = new[] { "zelt", "biwak", "nichts" }.Select(n => a.GetProperty(n).EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble())).ToArray()).ToArray(); _zeltEssen = Z(d, "zelt_zaehlt_essen_bis_m");
        a = d.GetProperty("rettung_helfer"); _gehen = Z(a, "gehen"); _helfer = new[] { Z(a, "flach"), Z(a, "schnee"), Z(a, "steil") }; _ueber7000 = Z(a, "ueber_7000_mehr"); _bote = Z(d, "bote_tempo_mal");
        a = d.GetProperty("tod"); _pause = Z(a, "pause_tage"); _pauseEng = Z(a, "pause_enge_tage"); _pauseMehr = Z(a, "pause_je_weiteres_unglueck"); _unglueck = Z(a, "je_weiteres_unglueck"); UnglueckZaehltTage = Z(a, "unglueck_zaehlt_tage"); _mehrTote = Z(a, "je_weiterer_toter"); _toteMax = Z(a, "mehr_tote_hoechstens");
        var u = a.GetProperty("ursache"); _ursache = new[] { Z(u, "route"), Z(u, "fehler"), Z(u, "krankheit") }; u = a.GetProperty("naehe"); _naehe = new[] { "fremder", "bekannter", "team", "freund", "eng" }.Select(n => Z(u, n)).ToArray();
        _trauer = a.GetProperty("eigenschaft").EnumerateObject().ToDictionary(p => Wesenszuege.NachName(p.Name), p => p.Value.GetDouble());
        _traegerLohn = Z(a, "hochtraeger_braucht_den_lohn"); MehrLohn = Z(a, "mehr_lohn"); _weiterAb = Z(a, "macht_weiter_ab"); _untenAb = Z(a, "bleibt_unten_ab"); _traegerWeg = Z(a, "hochtraeger_hoeren_auf_wenn_anteil_weg");
    }

    public double Reserve(Person p) => (p.Wesen.Hat(Wesen.Waghalsig) ? _waghalsig : p.Wesen.Hat(Wesen.Vorsichtig) ? _vorsichtig : _normal) * (p.Wesen.Hat(Wesen.Stur) ? _stur : 1);

    // ---- Auswege ----------------------------------------------------------------------------------------------------------------------------------

    public static Routenwechsel RouteWechseln(Zielgewicht gipfel, Zielgewicht route)
    {
        if (gipfel == Zielgewicht.Training && route == Zielgewicht.Training) return Routenwechsel.Gern;
        int d = (int)gipfel - (int)route; return d >= 2 ? Routenwechsel.Gern : d == 1 ? Routenwechsel.Notfalls : Routenwechsel.Zuletzt;
    }

    /// <summary>Der Leiter nimmt den ersten Ausweg, der sich ausgeht und unter seiner Grenze liegt. Bei den Tagen irrt er sich je nach Führung.</summary>
    /// <param name="zufall">Eine Zahl aus der Normalverteilung, einmal je Krise gezogen.</param>
    /// <param name="route">Wie wichtig ihm die Route ist, null wenn nur das Ziel zählt.</param>
    /// <returns>Der Ausweg, null heißt Schluss, und warum die anderen nicht gingen.</returns>
    public (Ausweg? Wahl, IReadOnlyList<(Ausweg Weg, Hinderungsgrund Warum)> Nein) Waehle(Person leiter, Vorrat stand, IReadOnlyList<Ausweg> wege, Zielgewicht ziel, double zufall, bool halb = true, Zielgewicht? route = null, Zielumstand? umstand = null)
    {
        double res = Reserve(leiter), f = Math.Exp(zufall * _irrtum[leiter[Faehigkeit.Fuehrung]]) * (1 + res); var nein = new List<(Ausweg, Hinderungsgrund)>(); var gz = route is { } r && r > ziel ? r : ziel;
        if (route is { } r2 && RouteWechseln(ziel, r2) != Routenwechsel.Gern) wege = wege.Where(w => !w.AndereRoute).Concat(wege.Where(w => w.AndereRoute)).ToArray();
        foreach (var w in wege)
        {
            Hinderungsgrund? g = w.AndereRoute && leiter.Wesen.Hat(Wesen.Starr) ? Hinderungsgrund.ZuStarr : w.Tage * f > stand.Tage + w.BringtTage ? Hinderungsgrund.Zeit : w.Leute > stand.Leute || w.Traeger > stand.Traeger ? Hinderungsgrund.Leute
                : w.Flaschen * (1 + res) > stand.Flaschen ? Hinderungsgrund.Sauerstoff : w.Geld > stand.Geld ? Hinderungsgrund.Geld : w.Gefahr > _e.Grenze(leiter, (umstand ?? new Zielumstand(ziel)) with { Ziel = w.AndereRoute ? ziel : gz, MehrAlsHalb = halb }) ? Hinderungsgrund.ZuGefaehrlich : null;
            if (g is null) return (w, nein);
            nein.Add((w, g.Value));
        }
        return (null, nein);
    }

    /// <summary>Das Geld reicht nicht: selbst zahlen, wenn ihm das Ziel das wert ist, sonst Hochträger heimschicken, sonst Schluss.</summary>
    public static (Geldweg Was, int Traeger) GeldKnapp(double fehlt, double erspartes, Zielgewicht ziel, int traeger, double lohnAmTag, double tage)
    {
        double anteil = ziel switch { Zielgewicht.Training => 0, Zielgewicht.Normal => .1, Zielgewicht.Gross => .4, _ => .8 };
        if (fehlt <= erspartes * anteil) return (Geldweg.ZahltSelbst, 0);
        int weg = (int)Math.Ceiling(fehlt / Math.Max(1, lohnAmTag * tage)); return weg <= traeger ? (Geldweg.SchicktHochtraegerHeim, weg) : (Geldweg.Schluss, traeger);
    }

    // ---- Überfällig und Suche -----------------------------------------------------------------------------------------------------------------------

    public bool Ueberfaellig(bool mitFunk, int verpasst = 0, double tageDanach = 0) => mitFunk ? verpasst >= _verpasst : tageDanach >= _tageDanach;

    /// <summary>So viele Tage hält jemand durch, der festsitzt.</summary>
    /// <param name="verletzt">0 bis 4 wie bei den Verletzungen.</param>
    public double HaeltDurch(double hoehe, Schutz schutz, double essenTage = 0, int verletzt = 0, bool oedem = false)
    {
        if (oedem) return Math.Min(2, HaeltDurch(hoehe, schutz, essenTage, verletzt));
        if (verletzt >= 4) schutz = Schutz.Nichts; else if (verletzt == 3 && schutz == Schutz.Zelt) schutz = Schutz.Biwak;
        var t = _haelt[(int)schutz]; double x = t[^1].Tage; foreach (var (bis, tage) in t) if (hoehe <= bis) { x = tage; break; }
        return x + (schutz == Schutz.Zelt && hoehe <= _zeltEssen ? essenTage : 0);
    }

    /// <summary>Es zählen Hinweg und Rückweg bis ins nächste Lager. Ohne Angabe dauert der Rückweg halb so lang.</summary>
    public HilfeAussicht Aussicht(double hoehe, Schutz schutz, double tageVermisst, double tageHin, double essenTage = 0, double? tageZurueck = null, int verletzt = 0, bool oedem = false)
    {
        double rest = HaeltDurch(hoehe, schutz, essenTage, verletzt, oedem) - tageVermisst, weg = tageHin + (tageZurueck ?? tageHin / 2);
        return rest >= weg ? HilfeAussicht.Gut : rest >= weg / 2 && rest > 0 ? HilfeAussicht.Gering : HilfeAussicht.Keine;
    }

    /// <summary>Wer heute suchen geht. Allein geht niemand. Ohne Aussicht gehen nur noch die Engsten, ein Freund höchstens als Begleiter.</summary>
    public IReadOnlyList<Person> Suchtrupp(IReadOnlyList<Person> gruppe, Func<Person, Naehe> naehe, Zielgewicht ziel, double gefahr, HilfeAussicht aussicht)
    {
        var r = new List<Person>();
        foreach (var p in gruppe)
        {
            var n = naehe(p); double g = _e.GrenzeRettung(p, n, ziel, aussicht == HilfeAussicht.Keine ? HilfeAussicht.Gut : aussicht);
            if (aussicht == HilfeAussicht.Keine) g = n >= Naehe.Freund ? g * _e.R.DableibenAnteil : -1;
            if (gefahr <= g) r.Add(p);
        }
        if (aussicht == HilfeAussicht.Keine) { var eng = r.Where(p => naehe(p) == Naehe.Eng).ToList(); if (eng.Count == 1) eng.AddRange(r.Where(p => !eng.Contains(p)).Take(1).ToArray()); r = eng; }
        return r.Count >= 2 ? r : Array.Empty<Person>();
    }

    /// <summary>Braucht es Hilfe von außen, und wie viele Helfer wären nötig?</summary>
    public (VonAussen Grund, int Helfer) HilfeVonAussen(bool geht, Bergegelaende wo, double hoehe, int helferDa, double tageRunter, double haeltTage, bool hilftMit = false)
    {
        int n = (int)(geht ? _gehen : _helfer[(int)wo] + (hoehe > 7000 ? _ueber7000 : 0));
        return (!geht && hoehe > 8000 && !hilftMit ? VonAussen.UeberAchttausend : helferDa < n ? VonAussen.ZuWenigLeute : tageRunter > haeltTage ? VonAussen.DauertZuLange : VonAussen.SchaffenEsSelbst, n);
    }
    public double MeldungTage(bool funk, double gehtageBisTelefon) => funk ? 0 : gehtageBisTelefon / _bote;

    // ---- Nach einem Todesfall --------------------------------------------------------------------------------------------------------------------------

    /// <summary>Macht er nach der Pause weiter? Dieselbe Rechnung wie beim Mitgehen, dazu Schreck und Trauer.</summary>
    /// <param name="unglueck">Das wievielte Unglück in drei Wochen.</param>
    public (NachTodAntwort Was, double Rechnung) NachTod(Person p, Zielgewicht ziel, Naehe naehe, Todesgrund ursache, int tote, double gefahr, IReadOnlyList<Person> fuer, Person? leiter = null, bool auftrag = true, bool hochtraeger = false, bool mehrLohn = false, int unglueck = 1, Zielumstand? umstand = null)
    {
        double m = 1; foreach (var (e, f) in _trauer) if (p.Wesen.Hat(e)) m *= f;
        double ab = _unglueck * (unglueck - 1) + _ursache[(int)ursache] + Math.Min(_toteMax, _mehrTote * (tote - 1)) + _naehe[(int)naehe] * m;
        double a = _e.Grenze(p, umstand ?? new Zielumstand(ziel)) - gefahr - ab + _e.Zuschlag(p, fuer, leiter, auftrag) + (hochtraeger ? _traegerLohn : 0) + (mehrLohn ? MehrLohn : 0);
        return (a >= _weiterAb ? NachTodAntwort.MachtWeiter : a >= _untenAb ? NachTodAntwort.BleibtUnten : NachTodAntwort.GehtHeim, a);
    }
    public double Pause(int unglueck = 1, bool eng = false) => (eng ? _pauseEng : _pause) + _pauseMehr * (unglueck - 1);
    public bool HochtraegerMachenWeiter(int gefragt, int weg) => weg <= _traegerWeg * gefragt;
}
