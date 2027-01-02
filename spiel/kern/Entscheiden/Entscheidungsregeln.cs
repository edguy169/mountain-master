using System.Text.Json;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>Wie wichtig einem ein Ziel ist (P170, P183). Halbrente zählt immer wie Training (P213).</summary>
public enum Zielgewicht : byte { Training, Normal, Gross, Traum }

/// <summary>Wetter, so grob wie es beim Entscheiden zählt.</summary>
public enum Bergwetter : byte { Gut, Wind, Schnee, WindSchnee, Sturm, Nebel, Gewitter, WindNebel }

/// <summary>Die Lage, um die es geht. Danach richtet sich, welches Können bei einer Stimme zählt.</summary>
public enum Lagenart : byte { NeueStelle, Gescheitert, GefahrVoraus, Wetter, Koerper, Ausruestung, Verirrt, Not, Planen, Gipfel, Umkehrzeit, Abstieg, Beben, Uneinig, Zwischenfall }

/// <summary>Wie nah man jemandem steht (P170, Helfen).</summary>
public enum Naehe : byte { Fremder, Bekannter, Team, Freund, Eng }

/// <summary>Kann man noch etwas ausrichten?</summary>
public enum HilfeAussicht : byte { Gut, Gering, Keine }

/// <summary>Wann jemand von selbst Tabletten nimmt (P121, Nachtrag S4.4c).</summary>
public sealed class Tablettenregeln
{
    public Stufe SchmerzAb { get; }
    public double AufputschUnter { get; }
    public double ZielNahM { get; }
    public Tablettenregeln(JsonElement d) { SchmerzAb = (Stufe)d.GetProperty("schmerz_ab_stufe").GetInt32(); AufputschUnter = d.GetProperty("aufputsch_unter_energie").GetDouble(); ZielNahM = d.GetProperty("ziel_nah_m").GetDouble(); }
}

/// <summary>Wann einer dem anderen Last abnimmt (P130, Nachtrag S4.4c).</summary>
public sealed class Lastregeln
{
    public double ErschoepftUnter { get; }
    public double Teil { get; }
    public double MagUeber { get; }
    public double ZurueckAb { get; }
    public Lastregeln(JsonElement d) { ErschoepftUnter = d.GetProperty("erschoepft_unter").GetDouble(); Teil = d.GetProperty("teil").GetDouble(); MagUeber = d.GetProperty("mag_ueber").GetDouble(); ZurueckAb = d.GetProperty("zurueck_ab").GetDouble(); }
}

public sealed record Tempowerte(double Punkte, double SpielTagestour, double SpielLang, double Hoechstens, double GueteGrund, double GueteJePunkt, double AbMal, double DuldungWaghalsigStur, double DuldungEhrgeizig, double KrankMal, double MuedeAb, double BergtagStunden);

/// <summary>Alle Zahlen zum Entscheiden am Berg aus daten/entscheiden_am_berg.json, einmal gelesen (P170).</summary>
public sealed class Entscheidungsregeln
{
    public double Grundgefahr { get; }
    /// <summary>Chance je Tag im Einsatz, dass das Atemgerät ausfällt, und je Punkt Überleben, es zu flicken (P170).</summary>
    public double GeraetKaputt(int jahr) => jahr <= 1979 ? _geraet.Bis : _geraet.Danach;
    public double GeraetFlicken { get; }
    public Tablettenregeln Tabletten { get; }
    public Lastregeln Last { get; }
    private readonly (double Bis, double Danach) _geraet;
    public double JePunktZuSchwer { get; }
    public double JeFehlversuch { get; }
    public double ZuSchwerAb { get; }
    public double Nacht { get; }
    public double VorratKnapp { get; }
    public double WegWeit { get; }
    public double AbstandNormal { get; }
    public double AbstandEntschlossen { get; }
    public double AbstandUnentschlossen { get; }
    public double Deckel { get; }
    public double UmstimmenJeWeitere { get; }
    public double UmstimmenHoechstens { get; }
    public double VerfassungNurRunter { get; }
    public double DableibenAnteil { get; }
    public double RueckwegUnbekanntMal { get; }
    /// <summary>So viel länger als der geplante darf ein anderer Weg hinunter höchstens sein (P170).</summary>
    public double UmwegHoechstensMal { get; }
    /// <summary>Ist alles, was sie noch tun können, so gefährlich, bleiben sie sitzen und rufen Hilfe.</summary>
    public double SitztFestAb { get; }
    public double KeineRettung { get; }
    /// <summary>Die laufende Bewertung am Berg: eigenes Tempo gegen Plan, Vorrat und Zustand (EICHEN-L). Alle Werte sind Annahmen.</summary>
    public Tempowerte Tempo { get; }
    public double ReichtNicht => Tempo.Punkte;
    /// <summary>Darunter reicht es für den Rückweg sicher nicht.</summary>
    public double RueckwegSicherNicht { get; }
    /// <summary>Ab dieser Chance ist ein Risiko überhaupt zu spüren.</summary>
    /// <summary>Über 8.000 m nehmen sie an einer Stelle so viel Sturzgefahr hin, um schneller zu sein.</summary>
    public double ObenHingenommen { get; }
    /// <summary>Weiter unten nehmen sie je Stelle nur so viel hin (EICHEN-C).</summary>
    public double UntenHingenommen { get; }
    /// <summary>Wann sie an einer Wand schlafen und nach dem ersten Tag umkehren (EICHEN-C).</summary>
    public (double WachBis, double FertigIn, double OhneSchlafAb, double EinZugBis, double WenigerAls, double Genug, double KenntAb, double NachziehenMal) ImFels { get; } public (double Ab, double Mal) LangeWand { get; }
    public double KleinsteChance => _chance[^1].Ab;
    public double VermisstNachStunden { get; }

    private readonly double[] _ziel, _rettung, _rettungAbzugZiel, _rettungAbzugNaehe, _rettungGering, _wetter, _verletzung, _kaelte, _hoehe, _hoeheOben, _andere, _faktorVerletzung;
    private readonly (double Ab, double Punkte)[] _chance, _rueckweg, _faktorEnergie, _faktorVerfassung, _stimmeEnergie;
    private readonly Dictionary<Wesen, double> _grenze, _umstimmen, _helfen, _helfenNah, _mitgehen;
    private readonly double _spanneVon, _spanneBis;
    private readonly (int Fels, double[] Anteil)[] _koennen;         // je Lage: Anteil Fels oder Eis und Anteile der zehn Fähigkeiten
    public double StimmeKoennen { get; }
    public double StimmeFuehrung { get; }
    public double StimmeWissen { get; }
    public double StimmeVertrauen { get; }
    public double StimmeFuehrerExpedition { get; }
    public double StimmeFuehrerFreunde { get; }
    public double StimmeRolle { get; }
    public double VertrauenJe { get; }
    public double FuehrungJe { get; }
    public double Auftrag { get; }
    public double Murrt { get; }
    public double Widerspricht { get; }
    public double Weigert { get; }
    private readonly double _bescheidenVorAnderen, _unsicherGescheitert;
    private readonly double[] _verirrt, _verirrtWetter, _vermisst, _vermisstWetter;
    private readonly double _verirrtNacht;

    private static readonly string[] Wetternamen = { "gut", "wind", "schnee", "wind_schnee", "sturm", "nebel", "gewitter" };

    public Entscheidungsregeln(JsonElement d)
    {
        static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
        static double[] L(JsonElement e) => e.EnumerateArray().Select(x => x.GetDouble()).ToArray();
        static (double, double)[] T(JsonElement e) => e.EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble())).ToArray();
        static double[] Namen(JsonElement e, params string[] n) => n.Select(x => e.GetProperty(x).GetDouble()).ToArray();
        static Dictionary<Wesen, double> Zuege(JsonElement e) => e.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Number && Wesenszuege.NachName(p.Name) != 0).ToDictionary(p => Wesenszuege.NachName(p.Name), p => p.Value.GetDouble());
        var nf = d.GetProperty("nacht_im_fels"); LangeWand = (Z(nf, "lange_wand_ab"), Z(nf, "lange_wand_mal")); ImFels = (Z(nf, "wach_bis"), Z(nf, "fertig_in"), Z(nf, "ohne_schlaf_ab"), Z(nf, "ein_zug_bis"), Z(nf, "weniger_als"), Z(nf, "genug"), Z(nf, "kennt_nachziehen_ab"), Z(nf, "nachziehen_mal"));
        ObenHingenommen = Z(d, "oben_hingenommen"); UntenHingenommen = Z(d, "unten_hingenommen"); Grundgefahr = Z(d, "grundgefahr"); JePunktZuSchwer = Z(d, "je_punkt_zu_schwer"); JeFehlversuch = Z(d, "je_fehlversuch"); ZuSchwerAb = Z(d, "zu_schwer_ab"); Nacht = Z(d, "nacht"); VorratKnapp = Z(d, "vorrat_knapp"); WegWeit = Z(d, "weg_weit");
        _ziel = Namen(d.GetProperty("ziel"), "training", "normal", "gross", "traum");
        string[] nah = { "fremder", "bekannter", "team", "freund", "eng" };
        _rettung = Namen(d.GetProperty("rettung"), nah); _rettungAbzugNaehe = Namen(d.GetProperty("rettung_abzug_naehe"), nah); _rettungGering = Namen(d.GetProperty("rettung_geringe_aussicht"), nah);
        _rettungAbzugZiel = Namen(d.GetProperty("rettung_abzug_ziel"), "training", "normal", "gross", "traum");
        _wetter = Namen(d.GetProperty("wetter"), Wetternamen); _verletzung = L(d.GetProperty("verletzung")); _kaelte = L(d.GetProperty("kaelte")); _hoehe = L(d.GetProperty("hoehe")); _hoeheOben = L(d.GetProperty("hoehe_oben")); _andere = L(d.GetProperty("andere")); _faktorVerletzung = L(d.GetProperty("faktor_verletzung"));
        _chance = T(d.GetProperty("chance_stufen")); _rueckweg = T(d.GetProperty("rueckweg")); _faktorEnergie = T(d.GetProperty("faktor_energie")); _faktorVerfassung = T(d.GetProperty("faktor_verfassung")); _stimmeEnergie = T(d.GetProperty("stimme_energie"));
        RueckwegSicherNicht = _rueckweg[^1].Ab;
        var a = d.GetProperty("abstand"); AbstandNormal = Z(a, "normal"); AbstandEntschlossen = Z(a, "entschlossen"); AbstandUnentschlossen = Z(a, "unentschlossen");
        Deckel = Z(d, "deckel"); _grenze = Zuege(d.GetProperty("grenze")); _umstimmen = Zuege(d.GetProperty("umstimmen")); UmstimmenJeWeitere = Z(d, "umstimmen_je_weitere"); UmstimmenHoechstens = Z(d, "umstimmen_hoechstens");
        _helfen = Zuege(d.GetProperty("helfen")); _helfenNah = Zuege(d.GetProperty("helfen_nahe_menschen")); _spanneVon = d.GetProperty("helfen_spanne")[0].GetDouble(); _spanneBis = d.GetProperty("helfen_spanne")[1].GetDouble();
        var s = d.GetProperty("stimme"); StimmeKoennen = Z(s, "koennen"); StimmeFuehrung = Z(s, "fuehrung"); StimmeWissen = Z(s, "wissen"); StimmeVertrauen = Z(s, "vertrauen"); StimmeFuehrerExpedition = Z(s, "fuehrer_expedition"); StimmeFuehrerFreunde = Z(s, "fuehrer_freunde"); StimmeRolle = Z(s, "rolle");
        var m = d.GetProperty("mitgehen"); VertrauenJe = Z(m, "vertrauen_je"); FuehrungJe = Z(m, "fuehrung_je"); Auftrag = Z(m, "auftrag"); Murrt = Z(m, "murrt"); Widerspricht = Z(m, "widerspricht"); Weigert = Z(m, "weigert"); _mitgehen = Zuege(m);
        VerfassungNurRunter = Z(d, "verfassung_unter_geht_nicht_weiter_hoch"); DableibenAnteil = Z(d, "dableiben_anteil_der_grenze"); UmwegHoechstensMal = Z(d, "umweg_hoechstens_mal"); SitztFestAb = Z(d, "sitzt_fest_ab"); RueckwegUnbekanntMal = Z(d, "rueckweg_unbekannt_mal"); KeineRettung = Z(d.GetProperty("keine_rettung_zuschlag"), "punkte"); VermisstNachStunden = Z(d, "vermisst_nach_stunden");
        var tp = d.GetProperty("tempo"); Tempo = new(Z(tp, "punkte"), Z(tp, "spiel_tagestour"), Z(tp, "spiel_lang"), Z(tp, "hoechstens"), Z(tp, "guete_grund"), Z(tp, "guete_je_punkt"), Z(tp, "ab_mal"), Z(tp, "duldung_waghalsig_stur"), Z(tp, "duldung_ehrgeizig"), Z(tp, "krank_mal"), Z(tp, "muede_ab"), Z(tp, "bergtag_stunden"));
        var g = d.GetProperty("grenze_dazu"); _bescheidenVorAnderen = Z(g, "bescheiden vor anderen (P297)"); _unsicherGescheitert = Z(g, "unsicher nach einer gescheiterten Tour (P297)");
        var k = d.GetProperty("koennen_je_lage"); string[] lagen = { "stelle", "stelle", "gefahr", "wetter", "koerper", "ausruestung", "verirrt", "not", "planen", "rueckzug", "rueckzug", "rueckzug", "gefahr" };
        _koennen = lagen.Select(n =>
        {
            var an = new double[Begriffe.AnzahlFaehigkeiten]; double fe = 0;
            foreach (var p in k.GetProperty(n).EnumerateObject()) if (p.Name == "fels_oder_eis") fe = p.Value.GetDouble(); else an[(int)NachName(p.Name)] = p.Value.GetDouble();
            return ((int)Math.Round(fe * 1000), an);
        }).ToArray();
        var v = d.GetProperty("suche_verirrt"); _verirrt = Namen(v, "grund", "orientierung", "bekannt", "stunde"); _verirrtWetter = Namen(v.GetProperty("wetter"), Wetternamen); _verirrtNacht = Z(v, "nacht");
        GeraetFlicken = Z(d, "sauerstoffgeraet_flicken_je_punkt_ueberleben"); Tabletten = new(d.GetProperty("tabletten")); Last = new(d.GetProperty("last_abnehmen")); v = d.GetProperty("sauerstoffgeraet_kaputt_je_tag"); _geraet = (Z(v, "bis_1979"), Z(v, "danach"));
        v = d.GetProperty("suche_vermisst"); _vermisst = Namen(v, "grund", "orientierung", "ueberleben", "ort_bekannt", "stunde", "stunden_max", "chance_min", "chance_max"); _vermisstWetter = Namen(v.GetProperty("wetter"), Wetternamen);
    }

    internal static Faehigkeit NachName(string n) => n switch
    {
        "fels" => Faehigkeit.Fels, "eis" => Faehigkeit.Eis, "ausdauer" => Faehigkeit.Ausdauer, "kraft" => Faehigkeit.Kraft, "hoehe" => Faehigkeit.Hoehe, "ueberleben" => Faehigkeit.Ueberleben, "orientierung" => Faehigkeit.Orientierung,
        "risiko" => Faehigkeit.Risiko, "nerven" => Faehigkeit.Nerven, "fuehrung" => Faehigkeit.Fuehrung, _ => throw new InvalidDataException("Fähigkeit " + n),
    };

    private static double Ab((double Ab, double Punkte)[] t, double x) { foreach (var (ab, p) in t) if (x >= ab) return p; return t[^1].Ab < 0 ? t[^1].Punkte : 0; }

    /// <summary>Zwischen den Stufen der Tabelle steigt es gleichmäßig, in der Mitte jeder Stufe gilt genau ihr Wert. Sonst macht ein Hauch mehr Gefahr aus 35 Punkten auf einmal 55 (EICHEN-B).</summary>
    public double Chance(double c)
    {
        int n = _chance.Length; if (c <= _chance[n - 1].Ab) return 0; double ab = Math.Log(_chance[n - 1].Ab), p = 0, x = Math.Log(c);
        for (int i = n - 1; i >= 0; i--)
        {
            double mitte = i > 0 ? (Math.Log(_chance[i].Ab) + Math.Log(_chance[i - 1].Ab)) / 2 : Math.Log(_chance[0].Ab) + (Math.Log(_chance[0].Ab) - Math.Log(_chance[1].Ab)) / 2;
            if (x < mitte) return p + (_chance[i].Punkte - p) * (x - ab) / (mitte - ab); (ab, p) = (mitte, _chance[i].Punkte);
        }
        return _chance[0].Punkte;
    }
    public double Rueckweg(double r) => r < RueckwegSicherNicht ? _rueckweg[^1].Punkte : Ab(_rueckweg, r);
    /// <summary>Wind, Schneefall oder Nebel zählt einzeln, Wind mit einem davon zählt als beides.</summary>
    public double Wetter(Bergwetter w) => _wetter[(int)(w == Bergwetter.WindNebel ? Bergwetter.WindSchnee : w)];
    private static int Sicht(Bergwetter w) => (int)(w == Bergwetter.WindNebel ? Bergwetter.Nebel : w);          // beim Suchen stört der Nebel, nicht der Wind
    public double Verletzung(int stufe) => _verletzung[stufe];
    public double Kaelte(int stufe) => _kaelte[stufe];
    public double Hoehe(int stufe) => _hoehe[stufe];
    /// <summary>So viel kommt dazu, wenn einer höhenkrank ist und sie oben bleiben oder weiter hinauf gehen.</summary>
    public double HoeheOben(int stufe) => _hoeheOben[stufe];
    public double Andere(int stufe) => _andere[Math.Min(3, stufe)];
    /// <summary>Wer fertig ist, dem kommt alles schlimmer vor.</summary>
    public double Schlimmer(double energie, double verfassung, int verletzt) => 1 + Ab(_faktorEnergie, energie) + Ab(_faktorVerfassung, verfassung) + _faktorVerletzung[verletzt];
    public double StimmeNach(double wert) => Ab(_stimmeEnergie, wert);
    public double Ziel(Zielgewicht z) => _ziel[(int)z];
    public double Rettung(Naehe n) => _rettung[(int)n];
    public double RettungAbzug(Naehe n, Zielgewicht z) => _rettungAbzugZiel[(int)z] * _rettungAbzugNaehe[(int)n];
    public double RettungGering(Naehe n) => _rettungGering[(int)n];
    /// <summary>Wievielmal so viel er mit dieser Eigenschaft in Kauf nimmt.</summary>
    public double Grenze(Wesen w) => _grenze[w];
    public double BescheidenVorAnderen => _bescheidenVorAnderen;
    public double UnsicherGescheitert => _unsicherGescheitert;
    /// <summary>Um so viel schwerer (oder leichter) lässt sich dieser Führer umstimmen.</summary>
    public double Umstimmen(Wesen w) => Summe(_umstimmen, w);
    public double Mitgehen(Wesen eines) => _mitgehen[eines];
    public double Helfen(Wesen w, bool nah) { double m = 1; foreach (var (e, f) in nah ? _helfenNah : _helfen) if (w.Hat(e)) m *= f; return nah ? m : Math.Clamp(m, _spanneVon, _spanneBis); }
    internal static double Summe(Dictionary<Wesen, double> t, Wesen w) { double s = 0; foreach (var (e, f) in t) if (w.Hat(e)) s += f; return s; }

    /// <summary>Das Können, das in dieser Lage zählt, gewichtet, 0 bis 10.</summary>
    public double Koennen(Lagenart lage, Func<Faehigkeit, double> koennen, bool eis)
    {
        var (fe, an) = _koennen[(int)lage]; double s = fe > 0 ? fe / 1000.0 * koennen(eis ? Faehigkeit.Eis : Faehigkeit.Fels) : 0;
        for (int i = 0; i < an.Length; i++) if (an[i] > 0) s += an[i] * koennen((Faehigkeit)i);
        return s;
    }

    /// <summary>Chance, in so vielen Stunden den Weg wiederzufinden.</summary>
    /// <param name="bekannt">So gut kennt er die Gegend, 0 bis 8.</param>
    public double FindetWeg(double orientierung, double bekannt, double stunden, Bergwetter w, bool nacht) =>
        Math.Clamp(_verirrt[0] + _verirrt[1] * orientierung + _verirrt[2] * Math.Min(8, bekannt) + _verirrt[3] * stunden - _verirrtWetter[Sicht(w)] - (nacht ? _verirrtNacht : 0), .04, .96);

    /// <summary>Chance, in so vielen Stunden jemanden zu finden, wenn man alle Felder schafft, auf denen er sein kann.</summary>
    /// <param name="ort">1, wenn man den Ort kennt, sonst weniger.</param>
    public double FindetVermissten(double orientierung, double ueberleben, double ort, double stunden, Bergwetter w) =>
        Math.Clamp(_vermisst[0] + _vermisst[1] * orientierung + _vermisst[2] * ueberleben + _vermisst[3] * ort + _vermisst[4] * Math.Min(_vermisst[5], stunden) - _vermisstWetter[Sicht(w)], _vermisst[6], _vermisst[7]);
}
