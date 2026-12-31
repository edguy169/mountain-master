using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Ein Weg vom letzten Ort mit Straße oder Flugplatz zum Basislager in einem bestimmten Jahr (P74, P171).</summary>
/// <param name="Gehtage">Reine Gehtage mit Trägern, ohne Pausen.</param>
/// <param name="Unruhig">Im Karakorum streiken Träger doppelt so oft.</param>
/// <param name="Tier">Welche Tragtiere man dort mieten kann (P349).</param>
public sealed record Marschweg(string Basislager, string Start, double StartHoehe, double Hoehe, double Gehtage, bool Unruhig = false, Tragtier Tier = Tragtier.Keins);

/// <summary>Was der Weg vom Wetter braucht.</summary>
public interface IMarschwetter
{
    Phase Wetter(DateOnly tag);
    Umgebung Luft(double hoehe, DateOnly tag, double stunde);
    bool Regenzeit(DateOnly tag);
}

/// <summary>Zahlen und Wege für Anmarsch und Rückmarsch (P74, P171, P184), aus daten/expedition.json und daten/anmarsch.json. Ohne eigenen Stand.</summary>
public sealed partial class Marschregeln
{
    private readonly JsonElement _wege; private readonly double _jeM, _ueberM, _flugM, _kleinMal, _regenMal, _regenAb, _krankWoche, _grobSturm, _grobSturmAb; private readonly Dictionary<Reserve, double> _pauseMal; private readonly int _kleinLeute, _kleinAusdauer, _grobLeute;
    public double TraegerKg { get; } public int StreikAb { get; } public double Verhandeln { get; } public int WegWert { get; } public double LastWegKg { get; } public double ZweiEtappenUnter { get; } public double SpaetAb { get; } public double GehenStunden { get; } public double Last { get; } public double PassUeber { get; } public double LangeKrankAb { get; } public int[] UmwegTage { get; }
    private readonly double _streik, _streikKarakorum, _letzteTage, _letzteMal, _wegWeg, _wegWegRegen, _lastWeg;

    public Marschregeln(JsonElement expedition, JsonElement anmarsch)
    {
        static double Z(JsonElement o, string n) => o.GetProperty(n).GetDouble(); _wege = anmarsch.GetProperty("basislager"); var a = expedition.GetProperty("anmarsch"); LiesTiere(a, out _yakAb, out double amTag, out double jeKopf); (TraegerAmTag, KgJeKopf) = (amTag, jeKopf);
        _jeM = Z(a, "pause_je_m"); _ueberM = Z(a, "pause_ueber_m"); _pauseMal = a.GetProperty("pause_mal").EnumerateObject().ToDictionary(p => Enum.Parse<Reserve>(p.Name), p => p.Value.GetDouble()); _flugM = Z(a, "flugplatz_m"); _kleinLeute = (int)Z(a, "klein_leute"); _kleinAusdauer = (int)Z(a, "klein_ausdauer"); _kleinMal = Z(a, "klein_mal"); TraegerKg = Z(a, "traeger_kg");
        var s = a.GetProperty("streik"); StreikAb = (int)Z(s, "ab_traegern"); _streik = Z(s, "je_tag"); _streikKarakorum = Z(s, "karakorum"); _letzteTage = Z(s, "letzte_tage"); _letzteMal = Z(s, "letzte_mal"); Verhandeln = Z(s, "verhandeln_je_fuehrung");
        s = a.GetProperty("weg_kaputt"); _wegWeg = Z(s, "je_tag"); _wegWegRegen = Z(s, "regenzeit"); UmwegTage = s.GetProperty("umweg_tage").EnumerateArray().Select(x => x.GetInt32()).ToArray(); WegWert = (int)Z(s, "wert"); s = a.GetProperty("last_weg"); _lastWeg = Z(s, "je_tag"); LastWegKg = Z(s, "kg");
        ZweiEtappenUnter = Z(a, "zwei_etappen_unter_m"); SpaetAb = Z(a, "spaet_ab_tagen"); s = a.GetProperty("regenzeit"); _regenMal = Z(s, "mal_jahresmittel"); _regenAb = Z(s, "mindestens"); GehenStunden = Z(a, "gehen_stunden"); Last = Z(a, "last"); PassUeber = Z(a, "pass_ueber_m"); LangeKrankAb = Z(a, "lange_krank_ab_tagen"); _krankWoche = Z(a, "krank_je_woche"); _grobLeute = (int)Z(a, "grob_krank_leute"); _grobSturm = Z(a, "grob_sturm"); _grobSturmAb = Z(a, "grob_sturm_ab");
    }

    // ---- Wege --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Basislager in diesem Gebirge. Was hier nicht steht, ist in höchstens einem Tag von der Straße erreichbar und gehört zur Tour.</summary>
    public IReadOnlyList<string> Basislager(int gebirge) => _wege.EnumerateArray().Where(b => b.GetProperty("massiv").GetInt32() == gebirge).Select(b => b.GetProperty("basislager").GetString()!).ToArray();

    /// <summary>Der Weg in diesem Jahr. null, wenn es das Basislager nicht gibt oder in dem Jahr noch niemand dorthin geht.</summary>
    /// <param name="flug">Bis zum Flugplatz fliegen, wenn es ihn schon gibt.</param>
    public Marschweg? Weg(string basislager, int jahr, bool flug = false, bool unruhig = false)
    {
        foreach (var b in _wege.EnumerateArray())
        {
            if (b.GetProperty("basislager").GetString() != basislager) continue; JsonElement? s = null, f = null; foreach (var x in b.GetProperty("start").EnumerateArray()) if (x.GetProperty("ab").GetInt32() <= jahr) s = x; if (flug) foreach (var x in b.GetProperty("flug").EnumerateArray()) if (x.GetProperty("ab").GetInt32() <= jahr) f = x;
            if (s is null && f is null) return null; double h = b.GetProperty("hoehe_m").GetDouble();
            return f is { } fl ? new(basislager, fl.GetProperty("ziel").GetString()!, Math.Min(_flugM, h), h, fl.GetProperty("gehtage").GetDouble(), unruhig, Tier(b)) : new(basislager, s!.Value.GetProperty("ort").GetString()!, s.Value.GetProperty("hoehe_m").GetDouble(), h, s.Value.GetProperty("gehtage").GetDouble(), unruhig, Tier(b));
        }
        return null;
    }

    /// <summary>Kleine, fitte Gruppen ohne Träger sind ein Drittel schneller (P74).</summary>
    public double Gehtage(Marschweg weg, int leute, double schwaechsteAusdauer, int traeger) => traeger == 0 && leute <= _kleinLeute && schwaechsteAusdauer >= _kleinAusdauer ? Math.Ceiling(weg.Gehtage * _kleinMal - 1e-6) : weg.Gehtage;
    /// <summary>Ein Ruhetag je 500 m, die das Basislager über 3.000 m liegt, für Mutige halb so viele, für Vorsichtige anderthalbmal so viele (P171).</summary>
    public int Ruhetage(Marschweg weg, Reserve art) => (int)Math.Round(Math.Max(0, weg.Hoehe - Math.Max(_ueberM, weg.StartHoehe)) / _jeM * _pauseMal[art]);
    public int Traeger(double kg) => (int)Math.Ceiling(kg / TraegerKg - 1e-9);

    // ---- Chancen -----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Chance auf einen Streik an diesem Tag. An den letzten beiden Tagen viermal so oft.</summary>
    /// <param name="rest">Gehtage, die nach heute noch fehlen.</param>
    public double Streik(int traeger, bool unruhig, double rest) => traeger < StreikAb ? 0 : (unruhig ? _streikKarakorum : _streik) * (rest < _letzteTage ? _letzteMal : 1);
    public double WegKaputt(bool regenzeit) => regenzeit ? _wegWegRegen : _wegWeg;
    public double LastWeg(int traeger) => traeger > 0 ? _lastWeg : 0;

    /// <summary>
    /// Fällt dieser Monat hier in die Regenzeit? ANNAHME: Es ist eine, wenn es anderthalbmal so oft regnet wie im Jahresmittel und an mehr als der Hälfte der schlechten Tage. Im Himalaya kommen damit Juni bis September heraus, in Karakorum und Alpen nichts.
    /// </summary>
    public bool Regenzeit(Wetterzone zone, int monat) => zone.Niederschlag[monat - 1] is var n && n >= _regenAb && n >= _regenMal * zone.Niederschlag.Average();

    // ---- Grob voraus --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Ein Anmarsch ohne Leute, nur Tage und was passiert, genau wie in verfahren/spiel/anmarsch_probe.py. Damit schätzt der Leiter zuhause, wann sie ankommen.</summary>
    public (int Tage, int Streiks, int WegeWeg, int LastenWeg, int Krank, int Stuerme) Grob(double gehtage, int pausen, double hoehe, int traeger, bool unruhig, bool regenzeit, Zufall r, double fuehrung = 5)
    {
        int tag = 0, st = 0, we = 0, la = 0, kr = 0, wi = 0;
        for (int geh = 1; geh <= gehtage; geh++)
        {
            tag++; double rest = gehtage - geh; if (traeger >= StreikAb && r.Random() < Streik(traeger, unruhig, rest)) { st++; if (r.Random() > Verhandeln * fuehrung) tag++; }
            if (r.Random() < WegKaputt(regenzeit)) { we++; tag += r.Choice(UmwegTage); } if (r.Random() < LastWeg(traeger)) la++; if (r.Random() < _krankWoche / 7 * _grobLeute) kr++;
            if (geh / gehtage > _grobSturmAb && hoehe > PassUeber && r.Random() < _grobSturm) { wi++; tag++; }
        }
        return (tag + pausen, st, we, la, kr, wi);
    }
    /// <summary>Wie viele Tage der Leiter einplant: die Mitte vieler Durchläufe, dazu 10 und 90 von 100.</summary>
    public (double Mitte, int Von, int Bis) Plane(Marschweg weg, double gehtage, int pausen, int traeger, bool regenzeit, Zufall r, double fuehrung = 5, int laeufe = 400)
    {
        var l = Enumerable.Range(0, laeufe).Select(_ => Grob(gehtage, pausen, weg.Hoehe, traeger, weg.Unruhig, regenzeit, r, fuehrung).Tage).Order().ToArray(); return (l.Average(), l[laeufe / 10], l[laeufe * 9 / 10]);
    }
}
