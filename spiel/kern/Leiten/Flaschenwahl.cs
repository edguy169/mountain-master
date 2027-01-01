using System.Text.Json;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

/// <summary>
/// Wer an einem Achttausender Flaschen nimmt (EICHEN-N Punkt 9). Es hängt an Berg, Jahr und Ansicht, nach den drei Zeilen aus dem Konzept (P59, P195): Geht es überhaupt? Ist es mir zu riskant? Ist es mir das wert?
/// Ob es denkbar ist, kommt von außen, denn das ändert sich mit dem, was in dieser Welt schon jemand geschafft hat.
/// </summary>
public sealed class Flaschenwahl
{
    private readonly (double Ab, double Hoehe, double Ausdauer)[] _braucht, _sicher; private readonly (double Ab, double Dazu)[] _hoehe; private readonly double _ab, _grund, _knapp, _knappUnter, _zuSchwer, _jeHoehe, _vertrauenAb; private readonly Entscheidung _e;
    /// <summary>Dazu kommt, was jeder Achttausender an Gefahr hat, so wie in der Planung zuhause.</summary>
    private const double Achttausender = 8;

    public Flaschenwahl(Datenbestand d, Entscheidung e)
    {
        static double Z(JsonElement x, string n) => x.GetProperty(n).GetDouble(); static (double, double)[] T(JsonElement x) => x.EnumerateArray().Select(y => (y[0].GetDouble(), y[1].GetDouble())).ToArray();
        _e = e; var x = d["fern"].GetProperty("expedition"); _ab = Z(x, "flaschen_ab_hoehe"); (double, double, double)[] D(string n) => x.GetProperty(n).EnumerateArray().Select(y => (y[0].GetDouble(), y[1].GetDouble(), y[2].GetDouble())).ToArray(); (_braucht, _sicher) = (D("ohne_flasche_koennen"), D("ohne_flasche_sicher")); var g = d["planung"].GetProperty("gefahr"); (_grund, _knapp, _knappUnter, _zuSchwer, _jeHoehe) = (Z(g, "grund"), Z(g, "je_punkt_knapp"), Z(g, "knapp_unter"), Z(g, "je_punkt_zu_schwer"), Z(g, "je_hoehe_ueber_5")); _hoehe = T(g.GetProperty("hoehe")); _vertrauenAb = d["glaube"].GetProperty("vertrauen_ab").GetDouble();
    }
    /// <summary>Darunter nimmt niemand Flaschen mit.</summary>
    public bool Fraglich(double gipfel) => gipfel >= _ab;

    /// <summary>Die eine Regel, ab wann jemand ohne Flasche geht, für Planung und Expedition (EICHEN-O Punkt 2): so viele Punkte hat er mehr, als es dort mindestens braucht. Unter 0 geht er nicht ohne.</summary>
    public double Luft(double hoehe, double ausdauer, double gipfel) => Ueber(_braucht, hoehe, ausdauer, gipfel);
    /// <summary>Wie viele Punkte er über dem liegt, womit es ziemlich sicher gut geht. Danach richtet sich, wie gefährlich es ihm vorkommt, denn mit der Untergrenze geht es nur gerade so (EICHEN-P Punkt 3).</summary>
    public double Risikoluft(double hoehe, double ausdauer, double gipfel) => Ueber(_sicher, hoehe, ausdauer, gipfel);
    private static double Ueber((double Ab, double Hoehe, double Ausdauer)[] t, double hoehe, double ausdauer, double gipfel) { var b = t.LastOrDefault(x => gipfel >= x.Ab); return Math.Min(hoehe - b.Hoehe, b.Ausdauer > 0 ? ausdauer - b.Ausdauer : double.PositiveInfinity); }
    public bool KannOhne(double hoehe, double ausdauer, double gipfel) => !Fraglich(gipfel) || Luft(hoehe, ausdauer, gipfel) >= 0;
    /// <summary>Ist es ihm das wert? Gerechnet wird wie zuhause beim Planen (P59): was ihm an Höhe fehlt und wie hoch es ist, gegen das, was er mit seinem Charakter für ein großes Ziel in Kauf nimmt.</summary>
    /// <param name="familie">Mit Familie nimmt er weniger in Kauf (P269).</param>
    public bool WillOhne(Person p, double gipfel, Zielgewicht ziel = Zielgewicht.Gross, double familie = 1)
    {
        if (Luft(p[Faehigkeit.Hoehe], p[Faehigkeit.Ausdauer], gipfel) < 0) return false; return Gefahr(p, gipfel) <= _e.Grenze(p, new Zielumstand(ziel, Familie: familie));
    }
    /// <summary>So gefährlich ist es für ihn ohne Flasche, auf der Skala, mit der sie zuhause planen.</summary>
    private double Gefahr(Person p, double gipfel)
    {
        double dazu = 0; foreach (var (ab, x) in _hoehe) if (gipfel >= ab) dazu = x; double kann = p[Faehigkeit.Hoehe], luft = Risikoluft(kann, p[Faehigkeit.Ausdauer], gipfel);
        return Achttausender + _grund + _knapp * Math.Clamp(_knappUnter - luft, 0, _knappUnter) + _zuSchwer * Math.Max(0, -luft) + Math.Max(dazu / 3, dazu - _jeHoehe * (kann - 5));
    }

    /// <summary>
    /// Wer ohne Flasche geht (EICHEN-P Punkt 1). Jeder entscheidet für sich. Der Leiter kann es ihm ausreden oder verbieten, aber niemanden ohne losschicken, der eine will.
    /// </summary>
    /// <param name="denkbar">Hält er es überhaupt für möglich? Wer dem Leiter genug vertraut, glaubt auch, was der glaubt (P195).</param>
    /// <param name="will">Will er ohne gehen? null heißt nach <see cref="WillOhne"/>. Beim Spieler steht hier, was er gewählt hat.</param>
    /// <param name="wort">Was der Leiter dazu sagt. null heißt nach <see cref="Wort"/>.</param>
    public int[] Ohne(Person leiter, IReadOnlyCollection<Person> kletterer, double gipfel, Func<Person, bool> denkbar, Func<Person, bool?>? will = null, Func<Person, Flaschenwort?>? wort = null)
    {
        bool er = denkbar(leiter); return kletterer.Where(p => will?.Invoke(p) ?? (!Fraglich(gipfel) || denkbar(p) && WillOhne(p, gipfel))).Where(p => (wort?.Invoke(p) ?? Wort(leiter, p, gipfel, er)) == Flaschenwort.Laesst).Select(p => p.Nummer).ToArray();
    }
    /// <summary>
    /// Was der Leiter sagt, wenn einer ohne gehen will. Er schaut mit seinen eigenen Grenzen auf ihn: Hält er es selbst für unmöglich oder für zu riskant, redet er ihm zu, und wer ihm genug vertraut, hört auf ihn.
    /// ANNAHME: Verbieten tun es nur Leiter, die alles in der Hand haben wollen, sich verantwortlich fühlen oder vorsichtig sind. Die anderen lassen ihn gehen.
    /// </summary>
    public Flaschenwort Wort(Person leiter, Person p, double gipfel, bool leiterHaeltFuerMoeglich)
    {
        if (p.Nummer == leiter.Nummer || !Fraglich(gipfel)) return Flaschenwort.Laesst; if (leiterHaeltFuerMoeglich && Luft(p[Faehigkeit.Hoehe], p[Faehigkeit.Ausdauer], gipfel) >= 0 && Gefahr(p, gipfel) <= _e.Grenze(leiter, new Zielumstand(Zielgewicht.Gross))) return Flaschenwort.Laesst;
        return p.Vertrauen(leiter) >= _vertrauenAb ? Flaschenwort.RedetEsAus : leiter.Wesen.Hat(Wesen.Kontrollierend | Wesen.Verantwortungsbewusst | Wesen.Vorsichtig) ? Flaschenwort.Verbietet : Flaschenwort.Laesst;
    }
    /// <summary>Nimmt jemand im Team Flaschen? Unter 8.000 m tut es niemand.</summary>
    public bool Nimmt(Person leiter, IReadOnlyCollection<Person> kletterer, double gipfel, Func<Person, bool> denkbar) => Ohne(leiter, kletterer, gipfel, denkbar).Length < kletterer.Count;
}

/// <summary>Was der Leiter dem sagt, der ohne Flasche gehen will.</summary>
public enum Flaschenwort : byte { Laesst, RedetEsAus, Verbietet }
