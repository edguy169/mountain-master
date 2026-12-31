using System.Text.Json;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was das Gelände bis zum Gipfel zulässt (P237).</summary>
public enum Gipfelgelaende : byte { SteilOderUnbekannt, SteilMitFixseil, GratUndFirn, LeichterSchnee }

/// <summary>Einer, der zum Gipfel will, so wie der Leiter ihn einschätzt.</summary>
/// <param name="Obergrenze">So hoch kann seine Energie noch steigen.</param>
/// <param name="ZuSchwer">Um so viel ist die schwerste bekannte Stelle zu schwer für ihn, 0 oder weniger heißt, er schafft sie.</param>
/// <param name="Versprochen">Ihm ist ein Platz versprochen (P234).</param>
public readonly record struct Anwaerter(Person Wer, double Obergrenze, double ZuSchwer, Zielgewicht Ziel = Zielgewicht.Normal, bool Versprochen = false);

/// <summary>Warum der Leiter Nein sagt.</summary>
public enum Absagegrund : byte { Keiner, NichtFit, ZuSchwach, AnderePassenBesser, ZuWenigVertrauen }

/// <summary>Wer zum Gipfel geht, wie viele zusammen gehen und wann der Leiter Ja sagt, wenn sich jemand meldet (P236, P237). Die Zahlen stehen in daten/expedition.json.</summary>
public sealed class Gipfelwahl
{
    private readonly double _energie, _schwer, _laenger, _abstand;
    private readonly int _verletzt, _steil, _steilRest, _seil, _grat, _eng, _helfer, _helferAb;
    private readonly double[] _vertrauen, _besser, _gleich, _schlechter;

    public Gipfelwahl(JsonElement d)
    {
        static double Z(JsonElement x, string n) => x.GetProperty(n).GetDouble(); static double[] L(JsonElement x, string n) => x.GetProperty(n).EnumerateArray().Select(y => y.GetDouble()).ToArray();
        var a = d.GetProperty("gipfelteam"); _energie = Z(a, "energie_grenze_ab"); _verletzt = (int)Z(a, "verletzt_hoechstens"); _schwer = Z(a, "zu_schwer_hoechstens");
        a = d.GetProperty("gipfelgruppe"); _steil = (int)Z(a, "steil_ohne_seil"); _steilRest = (int)Z(a, "steil_ohne_seil_rest"); _seil = (int)Z(a, "steil_mit_seil"); _grat = (int)Z(a, "grat_und_firn"); _eng = (int)Z(a, "enger_platz"); _helfer = (int)Z(a, "helfer"); _helferAb = (int)Z(a, "helfer_ab_leuten"); _laenger = Z(a, "plan_hoechstens_laenger");
        a = d.GetProperty("sagt_ja"); _abstand = Z(a, "abstand"); _vertrauen = L(a, "vertrauen"); _besser = L(a, "besser"); _gleich = L(a, "gleich"); _schlechter = L(a, "schlechter");
    }

    /// <summary>So viel darf die schwerste Stelle für einen zu schwer sein.</summary>
    public double HoechstensZuSchwer => _schwer;
    public bool KommtInFrage(in Anwaerter a) => a.Obergrenze >= _energie && a.Wer.Verletzt <= _verletzt && a.ZuSchwer <= _schwer;

    /// <summary>Wie gut er dafür ist, 0 bis 100: Mittel aus Höhe, Ausdauer und Können für die schwerste Stelle, mal 10, davon so viel Prozent, wie hoch seine Energie noch steigen kann.</summary>
    /// <param name="eis">Ist die schwerste bekannte Stelle Eis? Sonst zählt Fels.</param>
    public static double Wert(in Anwaerter a, bool eis) => (a.Wer[Faehigkeit.Hoehe] + a.Wer[Faehigkeit.Ausdauer] + a.Wer[eis ? Faehigkeit.Eis : Faehigkeit.Fels]) / 3 * 10 * a.Obergrenze / 100;

    /// <summary>In welcher Reihenfolge der Leiter die Plätze vergibt. Wer nicht in Frage kommt, fehlt.</summary>
    /// <param name="leiter">Nummer unter den Anwärtern, -1 wenn er nicht klettert.</param>
    /// <param name="nurDieExpedition">Er träumt nur davon, dass seine Expedition es schafft (P278), plant nur oder leitet für Verein oder Staat.</param>
    public IReadOnlyList<int> Reihenfolge(Person leiterPerson, IReadOnlyList<Anwaerter> leute, int leiter, bool eis, bool nurDieExpedition = false)
    {
        var da = Enumerable.Range(0, leute.Count).Where(i => KommtInFrage(leute[i])).ToList(); bool freunde = !nurDieExpedition && leiter >= 0 && leiterPerson.Wesen.Hat(Wesen.Egoistisch | Wesen.Verantwortungslos);
        int Rang(int i) => leute[i].Versprochen ? 0 : i == leiter && !nurDieExpedition && leute[i].Ziel >= Zielgewicht.Gross ? 1 : 2;
        // Freunde statt Bessere nur unter denen, die es schaffen können. Der Leiter ist nicht sein eigener Freund, er steht dann bei sich vorne
        double Zahl(int i) => freunde ? i == leiter ? 101 : leiterPerson.Sympathie(leute[i].Wer) + Wert(leute[i], eis) / 1000 : Wert(leute[i], eis);
        return da.OrderBy(Rang).ThenByDescending(Zahl).ToArray();
    }

    /// <summary>Das Gipfelteam: die Ersten der Reihe. Einer muss die schwerste Stelle vorsteigen können, sonst kommt der Beste, der es kann, für den Letzten hinein. Leer, wenn es keine zwei gibt oder keiner vorsteigen kann.</summary>
    public IReadOnlyList<int> Team(IReadOnlyList<int> reihe, IReadOnlyList<Anwaerter> leute, int groesse)
    {
        var t = reihe.Take(groesse).ToList(); if (t.Count < 2) return Array.Empty<int>();
        if (t.Any(i => leute[i].ZuSchwer <= 0)) return t;
        int k = reihe.Skip(t.Count).Where(i => leute[i].ZuSchwer <= 0).DefaultIfEmpty(-1).First(); if (k < 0) return Array.Empty<int>();
        int raus = t.FindLastIndex(i => !leute[i].Versprochen); t[raus < 0 ? ^1 : raus] = k; return t;
    }

    /// <summary>Hat er Freunde genommen, obwohl Bessere da waren? Das gilt als unfaire Auswahl.</summary>
    public static bool Unfair(IReadOnlyList<int> team, IReadOnlyList<int> reihe, IReadOnlyList<Anwaerter> leute, int leiter, bool eis) =>
        team.Where(i => i != leiter && !leute[i].Versprochen).Select(i => Wert(leute[i], eis)).DefaultIfEmpty(100).Min() is var schlechtester && reihe.Any(i => !team.Contains(i) && Wert(leute[i], eis) > schlechtester + 1e-9);

    /// <summary>Wie viele zusammen gehen (P237). Das Engste zählt.</summary>
    /// <param name="wollen">So viele sind fit und wollen.</param>
    /// <param name="team">So viele sind am Berg. Ab acht bleiben immer zwei Helfer zurück.</param>
    /// <param name="plaetze">Schlafplätze im letzten Lager ohne die Helfer, null wenn der Platz nicht begrenzt.</param>
    /// <param name="tageMit">Wie lange der ganze Plan mit so vielen dauert. null, wenn Vorräte nicht begrenzen.</param>
    public int WieViele(int wollen, int team, Gipfelgelaende gelaende, bool engerPlatz = false, int? plaetze = null, Func<int, double>? tageMit = null)
    {
        int n = Math.Min(wollen, team >= _helferAb ? team - _helfer : team);
        n = gelaende switch
        {
            Gipfelgelaende.SteilOderUnbekannt => n == _steilRest ? _steilRest : Math.Min(n, _steil),      // drei nur, wenn sonst einer übrig bleibt
            Gipfelgelaende.SteilMitFixseil => Math.Min(n, _seil),
            Gipfelgelaende.GratUndFirn => Math.Min(n, _grat),
            _ => n,
        };
        if (engerPlatz) n = Math.Min(n, _eng);
        if (plaetze is int p) n = Math.Min(n, p);
        if (tageMit is not null && n > 2) { double grenze = tageMit(2) * (1 + _laenger) + 1e-9; while (n > 2 && tageMit(n) > grenze) n--; }
        return Math.Max(0, n);
    }

    /// <summary>Sagt der Leiter Ja, wenn sich jemand für eine Gruppe oder den Gipfel meldet? Verglichen wird mit dem, der den Platz gerade hat, so wie der Leiter beide einschätzt.</summary>
    /// <returns>Die Chance und der Grund, wenn es ein Nein wird. Noch einmal gewürfelt wird erst, wenn sich etwas geändert hat.</returns>
    public (double Chance, Absagegrund Grund) SagtJa(in Anwaerter meldet, double wert, double wertDesAnderen, double vertrauen)
    {
        if (meldet.Obergrenze < _energie || meldet.Wer.Verletzt > _verletzt) return (0, Absagegrund.NichtFit);
        if (meldet.ZuSchwer > _schwer) return (0, Absagegrund.ZuSchwach);
        int v = vertrauen < _vertrauen[0] ? 0 : vertrauen <= _vertrauen[1] ? 1 : 2; double d = wert - wertDesAnderen;
        var t = d > _abstand ? _besser : d < -_abstand ? _schlechter : _gleich;
        return (t[v], ReferenceEquals(t, _schlechter) ? Absagegrund.AnderePassenBesser : Absagegrund.ZuWenigVertrauen);
    }
}
