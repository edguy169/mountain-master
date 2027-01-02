using System.Text.Json;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was an einem Plan geändert wird, der so nicht geht, in dieser Reihenfolge (P183).</summary>
public enum Planaenderung : byte { FrueherLos, MehrReserve, MehrOderStaerkereLeute, AndereRoute, AndererGipfel, Verschieben, ErstErkunden }

/// <summary>Wie nah ein neues Ziel am alten ist (P286).</summary>
public enum Zielschritt : byte { DasselbeAnders = 1, EigenesInDerNaehe = 2, FreundOderSpass = 3 }

/// <summary>Was vor Ort sonst noch möglich ist, wenn das eigene Ziel nicht mehr geht (P183).</summary>
/// <param name="Gefahr">Wie gefährlich es ihm vorkommt, 0 bis 100.</param>
public readonly record struct Anderesziel(int Nr, Zielgewicht Ziel, double Tage, double Gefahr, bool Erlaubt, double Geld, Zielschritt Schritt = Zielschritt.DasselbeAnders);

public enum Zielabsage : byte { WillHeim, KeineGenehmigung, ZuWenigTage, ZuWenigGeld, NichtWert, KeineLust }

/// <summary>Warum es keinen weiteren Versuch gibt (P225).</summary>
public enum Versuchsende : byte { Keines, ZeitUm, WillNicht, KoerperNicht, StelleZuSchwer }

/// <summary>Unten im Basislager: Reicht das, was man über die Strecke zum nächsten Lagerplatz weiß (P171, P225)?</summary>
public enum Untenbleiben : byte { HochgehenUndBauen, Fernglas, Zuschauen, AndereLinie }

/// <summary>Was er mit einem besseren Angebot macht, obwohl schon etwas geplant ist (P227).</summary>
public enum Angebotsantwort : byte { BeidesGeht, BleibtNichtGroesser, BleibtZuTeuer, BleibtBeimWort, Wechselt }

/// <summary>Umplanen: Plan ändern, vor Ort ein anderes Ziel suchen, noch ein Versuch, besseres Angebot (P183, P225, P227, P231, Vorlagen leiten.py, versuche_probe.py, umplanen_probe.py).</summary>
public sealed class Umplanen
{
    private readonly Leiterregeln _l;
    private readonly double _heimUnter, _spassAb, _vTraining, _vSonst, _vEnergie, _vVerletzt, _vRuhe, _vSchwer, _ruhePlus, _erkunden, _wortHalb, _zuschauen;
    private readonly double[] _rueckschlag, _anteil, _verlust; private readonly int _groesser; private readonly Wesen _wortTreu, _wortEgal;

    public Umplanen(JsonElement leiten, JsonElement versuche, JsonElement umplanen, Leiterregeln l)
    {
        _l = l; static double Z(JsonElement x, string n) => x.GetProperty(n).GetDouble(); static double O(JsonElement x, string n) => x.TryGetProperty(n, out var y) ? y.GetDouble() : 0;
        static double[] Ziel(JsonElement x) => new[] { O(x, "training"), O(x, "normal"), O(x, "gross"), O(x, "traum") }; static Wesen W(JsonElement x) => x.EnumerateArray().Aggregate(Wesen.Keines, (w, y) => w | Wesenszuege.NachName(y.GetString()!));
        var a = leiten.GetProperty("was_jetzt"); _heimUnter = Z(a, "verfassung_unter_will_heim"); _spassAb = Z(a, "nur_so_zum_spass_ab_verfassung");
        a = versuche.GetProperty("verfassung_ab"); _vTraining = Z(a, "training"); _vSonst = Z(a, "sonst"); _vEnergie = Z(versuche, "energie_obergrenze_ab"); _vVerletzt = Z(versuche, "verletzt_hoechstens"); _vRuhe = Z(versuche, "ruhetage"); _vSchwer = Z(versuche, "zu_schwer_ab"); _zuschauen = Z(versuche, "zuschauen_hoechstens_tage"); _rueckschlag = Ziel(versuche.GetProperty("rueckschlag")); _ruhePlus = Z(versuche, "ruhetag_plus");
        _anteil = Ziel(versuche.GetProperty("ohne_plan_b").GetProperty("anteil_erspartes")); _anteil[0] = _anteil[1]; _erkunden = Z(versuche.GetProperty("erkunden"), "hoechstens_anteil_expedition");
        a = umplanen.GetProperty("angebot"); _groesser = (int)Z(a, "stufen_groesser"); _verlust = Ziel(a.GetProperty("verlust_hoechstens")); _wortTreu = W(a.GetProperty("wort_brechen_nur_fuer_traum")); _wortEgal = W(a.GetProperty("wort_egal")); _wortHalb = Z(a, "wort_halb_ab_monaten");
    }

    /// <summary>In welcher Reihenfolge ein Plan geändert wird, der so nicht geht. Erst alles andere, dann die Route, je nachdem was ihm wichtiger ist.</summary>
    public IReadOnlyList<Planaenderung> Aenderungen(Zielgewicht gipfel, Zielgewicht route, bool hatAndereRoute = true)
    {
        var r = new List<Planaenderung> { Planaenderung.FrueherLos, Planaenderung.MehrReserve, Planaenderung.MehrOderStaerkereLeute };
        if (hatAndereRoute) r.Add(Planaenderung.AndereRoute);
        if (gipfel == Zielgewicht.Training && route == Zielgewicht.Training) r.Add(Planaenderung.AndererGipfel);
        r.Add(Planaenderung.Verschieben); return r;
    }

    /// <summary>Das eigene Ziel geht nicht mehr, aber man ist schon da. Erst zählt der Schritt, darin das Wichtigste, das sich ausgeht. -1 heißt heim.</summary>
    public (int Nr, IReadOnlyList<(int Nr, Zielabsage Warum)> Nein) WasJetzt(Person p, Vorrat stand, IEnumerable<Anderesziel> moeglich, bool willHeim = false)
    {
        if (willHeim || p.Verfassung < _heimUnter) return (-1, new[] { (-1, Zielabsage.WillHeim) });
        var nein = new List<(int, Zielabsage)>();
        foreach (var z in moeglich.OrderBy(m => m.Schritt).ThenByDescending(m => m.Ziel).ThenBy(m => m.Tage))
        {
            Zielabsage? x = !z.Erlaubt ? Zielabsage.KeineGenehmigung : z.Tage * (1 + _l.Reserve(p)) > stand.Tage ? Zielabsage.ZuWenigTage : z.Geld > stand.Geld ? Zielabsage.ZuWenigGeld : z.Gefahr > _l.E.Grenze(p, new Zielumstand(z.Ziel)) ? Zielabsage.NichtWert : z.Ziel == Zielgewicht.Training && p.Verfassung < _spassAb ? Zielabsage.KeineLust : null;
            if (x is null) return (z.Nr, nein); nein.Add((z.Nr, x.Value));
        }
        return (-1, nein);
    }

    // ---- Mehrere Versuche (P225) ---------------------------------------------------------------------------------------------------------------

    /// <summary>Versucht er es noch einmal? Gefragt wird nach jedem Versuch neu, eine feste Zahl gibt es nicht.</summary>
    /// <param name="tage">Was im Plan noch übrig ist, bis Essen, Genehmigung oder Urlaub aus sind.</param>
    /// <param name="tageVersuch">Der nächste Versuch.</param>
    /// <param name="umwegOderHaken">Er kennt einen Umweg oder hat Haken dabei.</param>
    public Versuchsende NochEinmal(Person p, double obergrenze, Zielgewicht ziel, double tage, double tageVersuch, double tageHeim, double zuSchwer = 0, bool umwegOderHaken = false) =>
        tage < _vRuhe + tageVersuch + tageHeim ? Versuchsende.ZeitUm : p.Verfassung < (ziel == Zielgewicht.Training ? _vTraining : _vSonst) ? Versuchsende.WillNicht
        : obergrenze < _vEnergie || p.Verletzt > _vVerletzt ? Versuchsende.KoerperNicht : zuSchwer >= _vSchwer && !umwegOderHaken ? Versuchsende.StelleZuSchwer : Versuchsende.Keines;
    public double Ruhetage => _vRuhe;
    /// <summary>So viele Tage schaut man höchstens zu (P221).</summary>
    public double ZuschauenHoechstens => _zuschauen;
    /// <summary>Bleibt man noch unten, oder geht man hoch und baut das nächste Lager? Es zählt nur die Strecke bis dorthin, alles darüber sieht man von oben besser.</summary>
    /// <param name="grau">Unbekannter Anteil dieser Strecke, 0 bis 1.</param>
    /// <param name="hoechstens">So viel nimmt er hin, 5, 15 oder 30 % (P168).</param>
    /// <param name="gefahrPasst">Liegt sie unter seiner Grenze (P170)?</param>
    public Untenbleiben Unten(double grau, double hoechstens, bool gefahrPasst, double tageZugeschaut) =>
        grau <= hoechstens && gefahrPasst ? Untenbleiben.HochgehenUndBauen : tageZugeschaut >= _zuschauen ? Untenbleiben.AndereLinie : grau <= hoechstens ? Untenbleiben.Zuschauen : Untenbleiben.Fernglas;
    /// <summary>So viel Verfassung bringt ein Ruhetag im Basislager.</summary>
    public double RuhetagPlus => _ruhePlus;
    /// <summary>So viel Verfassung kostet ein Versuch, der nicht geklappt hat, vor Charakter und Nerven.</summary>
    public double Rueckschlag(Zielgewicht ziel) => _rueckschlag[(int)ziel];

    /// <summary>Fährt er hin, obwohl er zuhause noch zu wenig über seine Linie weiß?</summary>
    /// <param name="kostet">Was es ihn zusätzlich kostet. Wer schon in der Gegend ist, zahlt fast nichts extra.</param>
    public bool FaehrtHin(Zielgewicht ziel, bool planB, double kostet, double erspartes, bool normaleRegelnErlauben, bool abenteuerlustig = false, bool vorsichtig = false, bool schonInDerGegend = false)
    {
        if (planB) return normaleRegelnErlauben;
        if (vorsichtig && !schonInDerGegend) return false;
        int i = Math.Max((int)Zielgewicht.Normal, (int)ziel - (abenteuerlustig ? 0 : 1));
        return kostet <= _anteil[i] * erspartes;
    }

    /// <summary>Lohnt sich eine eigene Reise zum Erkunden (P231)? Kostet sie mehr als halb so viel wie die Expedition, fährt man gleich richtig hin.</summary>
    public bool ErstErkunden(double kostenErkundung, double kostenExpedition, bool bilderReichen = false) => !bilderReichen && kostenErkundung <= _erkunden * kostenExpedition;

    // ---- Besseres Angebot (P227) ------------------------------------------------------------------------------------------------------------------

    /// <param name="verlust">Was wirklich weg wäre, vor allem die Genehmigung.</param>
    /// <param name="kostenNeu">Was er selbst zahlen muss.</param>
    /// <param name="darfAusgeben">Nach den normalen Regeln fürs Geld, nach Abzug des Verlusts.</param>
    /// <param name="zugesagtEinemFreund">Treue brechen einem Freund gegenüber ihr Wort gar nicht (P297).</param>
    public Angebotsantwort BesseresAngebot(Zielgewicht alt, Zielgewicht neu, bool beidesGeht, double verlust, double erspartes, double kostenNeu, double darfAusgeben, bool zugesagt = false, Wesen wesen = Wesen.Keines, bool zugesagtEinemFreund = false)
    {
        if (beidesGeht) return Angebotsantwort.BeidesGeht;
        if (neu - alt < _groesser) return Angebotsantwort.BleibtNichtGroesser;
        if (verlust > _verlust[(int)neu] * erspartes || kostenNeu > darfAusgeben) return Angebotsantwort.BleibtZuTeuer;
        if (zugesagt && (zugesagtEinemFreund && wesen.Hat(Wesen.Treu) || wesen.Hat(_wortTreu) && neu != Zielgewicht.Traum)) return Angebotsantwort.BleibtBeimWort;
        return Angebotsantwort.Wechselt;
    }
    /// <summary>Wie schwer es zählt, dass er sein Wort bricht: ganz, oder halb, wenn es lange genug vorher war (P84). Egoistischen ist es egal.</summary>
    public double WortGebrochen(double monateVorher) => monateVorher > _wortHalb ? .5 : 1;
    public bool WortIstIhmEgal(Wesen w) => w.Hat(_wortEgal);
}
