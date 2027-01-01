using System.Text.Json;

namespace MountainMaster.Kern.Welt;

/// <summary>Woher man weiß, wie das Wetter wird (P80).</summary>
public enum Wetterquelle { NurHimmel, Radio, EigenerDienst }

/// <summary>
/// Die Wettervorhersage (S1.3, P80, P302). Sie nennt je Tag die Phase, also gut, schlecht oder Sturm, und kann falsch sein, dann nennt sie die Nachbarphase.
/// Das Wetter selbst ändert sich nicht. Gewürfelt wird fest aus Welt, Zone, heutigem Tag und Zieltag, beim Neuladen steht also dasselbe im Bericht.
/// </summary>
public sealed class Vorhersage
{
    public const int Tage = 14;

    private readonly Wetter _wetter;
    private readonly int[] _jahre, _bisTag;
    private readonly double[][] _radio;
    private readonly double[] _dienst, _himmel, _jePunkt, _merktBei, _merktStunden, _kostenRadio, _kostenDienst;
    private readonly double _abgelegen, _antarktis, _hoechstens, _radioAb, _abTreffer;
    private readonly HashSet<string> _abgelegeneLagen, _antarktischeLagen;

    public Vorhersage(Wetter wetter, JsonElement werteNachJahr)
    {
        _wetter = wetter;
        _jahre = Jahreswerte.Ganze(werteNachJahr.GetProperty("jahre"));
        var v = werteNachJahr.GetProperty("vorhersage");
        _bisTag = Jahreswerte.Ganze(v.GetProperty("bis_tag"));
        _radio = v.GetProperty("radio").EnumerateArray().Select(Jahreswerte.Zahlen).ToArray();
        _dienst = Jahreswerte.Zahlen(v.GetProperty("eigener_dienst_besser"));
        _himmel = Jahreswerte.Zahlen(v.GetProperty("nur_himmel"));
        _jePunkt = Jahreswerte.Zahlen(v.GetProperty("je_punkt_risikoeinschaetzung"));
        _radioAb = v.GetProperty("radio_ab_stunden").GetDouble(); _abTreffer = v.GetProperty("ab_trefferchance").GetDouble();
        _abgelegen = v.GetProperty("abgelegen_weniger").GetDouble();
        _antarktis = v.GetProperty("antarktis_weniger").GetDouble();
        _hoechstens = v.GetProperty("hoechstens").GetDouble();
        _abgelegeneLagen = v.GetProperty("abgelegen_grosswetterlagen").EnumerateArray().Select(e => e.GetString()!).ToHashSet(StringComparer.Ordinal);
        _antarktischeLagen = v.GetProperty("antarktis_grosswetterlagen").EnumerateArray().Select(e => e.GetString()!).ToHashSet(StringComparer.Ordinal);
        var (bei, stunden) = Jahreswerte.Tabelle(v.GetProperty("umschwung_merkt_stunden_vorher"));
        _merktBei = bei.Select(x => (double)x).ToArray(); _merktStunden = stunden;
        _kostenRadio = Jahreswerte.Zahlen(v.GetProperty("kosten_radio_m_am_tag"));
        _kostenDienst = Jahreswerte.Zahlen(v.GetProperty("kosten_eigener_dienst_m_am_tag"));
    }

    /// <summary>Wie oft die Vorhersage für einen einzelnen Tag stimmt. voraus: 1 bis 14 Tage.</summary>
    public double Trefferchance(string zone, int jahr, int voraus, Wetterquelle quelle, double risikoeinschaetzung)
    {
        if (voraus is < 1 or > Tage) throw new ArgumentOutOfRangeException(nameof(voraus));
        int i = 0;
        while (voraus > _bisTag[i]) i++;
        double c = quelle == Wetterquelle.NurHimmel ? _himmel[i] : Jahreswerte.Gleitend(_jahre, _radio[i], jahr) + (quelle == Wetterquelle.EigenerDienst ? _dienst[i] : 0);
        c += _jePunkt[i] * (risikoeinschaetzung - 5);
        string lage = _wetter.Zone(zone).Lage;
        if (_abgelegeneLagen.Contains(lage)) c -= _abgelegen;
        else if (_antarktischeLagen.Contains(lage)) c -= _antarktis;
        return Math.Min(_hoechstens, c);
    }

    /// <summary>So viele Tage voraus taugt der Bericht noch etwas: bis dahin stimmt er mindestens so oft (EICHEN-L).</summary>
    public int Reichweite(string zone, int jahr, Wetterquelle quelle, double risikoeinschaetzung)
    {
        int d = 0; while (d < Tage && Trefferchance(zone, jahr, d + 1, quelle, risikoeinschaetzung) >= _abTreffer) d++; return d;
    }

    /// <summary>Wer den Wetterbericht mitnimmt: alle außer leichten Zweierteams ohne Vorsichtige (Konzept P176, EICHEN-L, ANNAHME).</summary>
    public static Wetterquelle Ausruestung(int leute, bool vorsichtig) => leute > 2 || vorsichtig ? Wetterquelle.Radio : Wetterquelle.NurHimmel;

    /// <summary>Auf einer Tour lohnt das Radio erst, wenn sie länger als einen Tag dauert.</summary>
    public Wetterquelle Ausruestung(int leute, bool vorsichtig, double stundenUnterwegs) => stundenUnterwegs > _radioAb ? Ausruestung(leute, vorsichtig) : Wetterquelle.NurHimmel;

    /// <summary>So viele Stunden muss eine Tour noch dauern, damit sich die Frage nach den nächsten Tagen stellt.</summary>
    public double LangeTour => _radioAb;

    /// <summary>Die Phase eines Tages ist die, die um 8 Uhr morgens läuft (Annahme, ein Tag kann mehrere Phasen haben).</summary>
    public Phase Tagesphase(string zone, DateOnly tag) => _wetter.PhaseAn(zone, tag, 1).Art;

    /// <summary>
    /// Was die Vorhersage heute für heute und die nächsten Tage nennt. Stelle 0 ist heute und stimmt immer, man sieht es ja. Die Risikoeinschätzung ist die dessen, der sie liest.
    /// </summary>
    public Phase[] Fuer(string zone, DateOnly heute, int tage, Wetterquelle quelle, double risikoeinschaetzung)
    {
        tage = Math.Clamp(tage, 0, Tage);
        var aus = new Phase[tage + 1];
        aus[0] = Tagesphase(zone, heute);
        int nr = Wetter.TagNr(heute);
        for (int d = 1; d <= tage; d++)
        {
            var echt = Tagesphase(zone, heute.AddDays(d));
            var (wurf, seite) = Wurf(zone, nr, d);
            aus[d] = wurf < Trefferchance(zone, heute.Year, d, quelle, risikoeinschaetzung) ? echt : echt switch
            {
                Phase.Gut or Phase.Sturm => Phase.Schlecht,
                _ => seite < .5 ? Phase.Gut : Phase.Sturm,        // beide Nachbarn gleich oft (Annahme)
            };
        }
        return aus;
    }

    /// <summary>
    /// Ob es am Gipfel an dem Tag stürmt, so wie es angesagt ist, mit derselben Trefferchance wie beim Wetter (EICHEN-N Punkt 6). Stelle 0 ist heute, das sieht man an der Schneefahne.
    /// ANNAHME: Liegt die Ansage falsch, nennt sie, was dort in den letzten zwei Wochen an einem anderen Tag war. So ist ein seltener Sturm auch selten angesagt.
    /// </summary>
    public bool GipfelsturmAngesagt(string zone, DateOnly heute, int voraus, Wetterquelle quelle, double risikoeinschaetzung, Func<DateOnly, bool> stuermt)
    {
        if (voraus <= 0 || voraus > Tage) return stuermt(heute.AddDays(Math.Max(0, voraus))); var (wurf, seite) = Wurf(zone + "|gipfel", Wetter.TagNr(heute), voraus);
        return stuermt(wurf < Trefferchance(zone, heute.Year, voraus, quelle, risikoeinschaetzung) ? heute.AddDays(voraus) : heute.AddDays(-Math.Min(Wetter.TagNr(heute), 1 + (int)(seite * Tage))));
    }

    private (double, double) Wurf(string zone, int nr, int d)
    {
        if (_wuerfe.TryGetValue((zone, nr, d), out var da)) return da; if (_wuerfe.Count > 5000) _wuerfe.Clear();
        var r = new Zufall($"{_wetter.Saat}|vorhersage|{zone}|{nr}|{nr + d}"); return _wuerfe[(zone, nr, d)] = (r.Random(), r.Random());
    }
    private readonly Dictionary<(string, int, int), (double, double)> _wuerfe = new();

    /// <summary>So viele Stunden vorher merkt man am Berg, dass das Wetter umschlägt: bis 3 eine, mit 5 zwei, ab 8 vier Stunden, dazwischen gleitend.</summary>
    public double MerktUmschwungStunden(double risikoeinschaetzung) => Tabelle.Zwischen(_merktBei, _merktStunden, risikoeinschaetzung);

    /// <summary>Kosten am Tag in M.</summary>
    public double Kosten(Wetterquelle quelle, int jahr) => quelle switch
    {
        Wetterquelle.Radio => Jahreswerte.Gleitend(_jahre, _kostenRadio, jahr),
        Wetterquelle.EigenerDienst => Jahreswerte.Gleitend(_jahre, _kostenDienst, jahr),
        _ => 0,
    };
}
