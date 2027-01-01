using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Beziehungen;

/// <summary>Alle Zahlen für das Thema Beziehungen, einmal aus daten/ gelesen, danach nur noch nachgeschlagen. Eigenschaften stehen als Bits bereit, dann kostet ein Vergleich nichts.</summary>
internal sealed partial class Beziehungsdaten
{
    private static readonly ConditionalWeakTable<Datenbestand, Beziehungsdaten> Fertige = new();
    public static Beziehungsdaten Von(Karriereregeln r, Anlage a) { lock (Fertige) { if (!Fertige.TryGetValue(r.Daten, out var x)) Fertige.Add(r.Daten, x = new Beziehungsdaten(r, a)); return x; } }

    private readonly Karriereregeln _r;
    private readonly Anlage _a;
    private readonly Dictionary<string, byte> _nachName = new(StringComparer.Ordinal);

    /// <summary>Dieselben Werte wie am Berg (P94, P130).</summary>
    public Beziehungsregeln Berg { get; }

    private Beziehungsdaten(Karriereregeln r, Anlage a)
    {
        (_r, _a) = (r, a);
        foreach (var p in r.Daten["kuerzel"].GetProperty("eigenschaften").EnumerateObject()) if (a.Eigenschaften.Finde(p.Value.GetProperty("kuerzel").GetString()!) is { } e) _nachName[p.Name] = e.Nr;
        _wesen = a.Eigenschaften.Alle.Select(e => Wesenszuege.Von(new Kletterer { Eigenschaften = new List<byte> { e.Nr } }, a.Eigenschaften)).ToArray();
        Berg = new Beziehungsregeln(r.Daten["beziehungen"], r.Daten["eigenschaften_wirkung"]);
        LiesStufen(r.Daten["beziehungen_karriere"]);
        LiesKennen(r.Daten["kennen"]);
        var eigene = r.Daten["privatleben_karriere"];
        LiesFamilie(r.Daten["familie_npc"], eigene, r.Daten["partner"]);
        LiesTreffen(r.Daten["kennenlernen"], eigene);
        LiesAenderungen(r.Daten["eigenschaften_aenderungen"]);
        LiesPartner(r.Daten["partner"], r.Daten["heirat_und_kinder"], eigene);
        LiesGlaube(r.Daten["glaube"]);
        LiesMentor(r.Daten["mentor"]);
        LiesTricks(r.Daten["erzaehlen"]);
        VerschlossenMal = r.Daten["eigenschaften_wirkung"].GetProperty("verschlossen").GetProperty("abende_bis_sympathie_mal").GetDouble(); LiesAbende(r.Daten["leute_kennenlernen"], r.Daten["beziehungen_karriere"]);
    }

    // ---- Hilfen beim Lesen ------------------------------------------------------------------------------------------------------------

    internal static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
    internal static int G(JsonElement e, string n) => e.GetProperty(n).GetInt32();
    internal static (double V, double S) Zwei(JsonElement e) => (e[0].GetDouble(), e[1].GetDouble());
    /// <summary>Eine Eigenschaft bei ihrem deutschen Namen, so wie er in den Daten steht.</summary>
    internal byte Nr(string name) => _nachName.TryGetValue(name.ToLowerInvariant(), out byte n) ? n : throw new InvalidDataException("Diese Eigenschaft gibt es nicht: " + name);
    internal UInt128 Bit(string name) => UInt128.One << Nr(name);
    internal UInt128 Maske(JsonElement namen) { UInt128 m = 0; foreach (var n in namen.EnumerateArray()) m |= Bit(n.GetString()!); return m; }
    internal UInt128 Maske(params string[] namen) { UInt128 m = 0; foreach (string n in namen) m |= Bit(n); return m; }
    internal static int Zahl(UInt128 wer, UInt128 was) => (int)UInt128.PopCount(wer & was);
    internal static UInt128 Zuege(Kletterer k) { UInt128 m = 0; foreach (byte e in k.Eigenschaften) m |= UInt128.One << e; return m; }

    private readonly Wesen[] _wesen;
    /// <summary>Dasselbe wie <see cref="Wesenszuege.Von"/>, nur ohne Nachschlagen, denn hier wird sehr oft gefragt.</summary>
    internal Wesen WesenVon(Kletterer k) { var w = Wesen.Keines; foreach (byte e in k.Eigenschaften) w |= _wesen[e]; return w; }

    /// <summary>Ein Wert, der sich zwischen den genannten Jahren gleichmäßig ändert.</summary>
    internal static double Gleitend(IReadOnlyList<(int Jahr, double Wert)> t, double jahr)
    {
        if (jahr <= t[0].Jahr) return t[0].Wert;
        for (int i = 1; i < t.Count; i++) if (jahr <= t[i].Jahr) return t[i - 1].Wert + (t[i].Wert - t[i - 1].Wert) * (jahr - t[i - 1].Jahr) / (t[i].Jahr - t[i - 1].Jahr);
        return t[^1].Wert;
    }
    /// <summary>Ein Wert, der in den genannten Jahren springt.</summary>
    internal static double Stufig(IReadOnlyList<(int Jahr, double Wert)> t, int jahr) { double w = t[0].Wert; foreach (var (j, x) in t) if (jahr >= j) w = x; return w; }
    internal static (int, double)[] JahrTabelle(JsonElement e) => e.EnumerateObject().Where(p => char.IsAsciiDigit(p.Name[0])).Select(p => (int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), p.Value.GetDouble())).OrderBy(x => x.Item1).ToArray();

    // ---- Freund, Rivale, Ruf (P130) ------------------------------------------------------------------------------------------------------

    internal sealed record Stufenregel(int Erlebt, int Projekte, int Gute, int Jahre, double Vertrauen, double Sympathie, double EndetV, double EndetS, int StartTouren, int StartGute);
    /// <summary>Freund, enger und bester Freund, in dieser Reihenfolge.</summary>
    public Stufenregel[] Stufen { get; private set; } = Array.Empty<Stufenregel>();
    public (int Projekte, int Jahre) Teamkollege { get; private set; }
    public (int Touren, int Projekte, int Team) Seilpartner { get; private set; }
    public double JeGutemAnlass { get; private set; }
    public (double Ab, double Fair, double Umstritten, double Unfair, double Weniger, int Jahre, int Hoechstens) Rivale { get; private set; }
    public (double Schlecht, double Gut) Weitererzaehlt { get; private set; }
    public (double Ab, int WiederNach, double Streit, int Erste) Entschuldigung { get; private set; }
    public (double V, double S) WortGehalten { get; private set; }
    /// <summary>Anlässe aus der Tabelle im Konzept, die nicht der Berg meldet, sondern die man erst danach sieht (REDWM 56).</summary>
    public (double V, double S) DurchIhnGescheitert { get; private set; } public (double V, double S) AmWetterGescheitert { get; private set; } public (double V, double S) AlleInGefahr { get; private set; } public (double V, double S) RechtBehalten { get; private set; } public (double V, double S) Entdeckt { get; private set; }
    public (int Andere, int Spieler) Hoechstens { get; private set; }
    public double ZerstrittenUnter { get; private set; }
    internal sealed record Rufregel(double Vertrauen, int Mal);
    public Dictionary<Partnerruf, Rufregel> Schlechte { get; } = new();
    public (double Vertrauen, int Touren) GuterLeiter { get; private set; }
    public (double Vertrauen, int Touren, int Jahre) Zuverlaessig { get; private set; }
    public (int Jahre, double Ansehen, double Anteil) Ruf { get; private set; }
    public (double ZurueckV, double ZurueckS, double Ruecksicht, double Egoistisch) Rufanlass { get; private set; }

    private void LiesStufen(JsonElement d)
    {
        var s = d.GetProperty("stufen");
        Stufen = new[] { "Freund", "EngerFreund", "BesterFreund" }.Select(n => s.GetProperty(n)).Select(x => new Stufenregel(G(x, "erlebt"), G(x, "projekte"), G(x, "gute"), G(x, "jahre"), Z(x, "vertrauen"), Z(x, "sympathie"), Z(x, "endet_vertrauen"), Z(x, "endet_sympathie"),
            G(x.GetProperty("zum_start"), "touren"), G(x.GetProperty("zum_start"), "gute"))).ToArray();
        var t = d.GetProperty("teamkollege"); Teamkollege = (G(t, "projekte"), G(t, "jahre"));
        t = d.GetProperty("seilpartner"); Seilpartner = (G(t, "touren"), G(t, "projekte"), G(t, "team_hoechstens"));
        JeGutemAnlass = Z(d.GetProperty("gute_anlaesse"), "je_punkte_sympathie");
        t = d.GetProperty("rivale"); Rivale = (Z(t, "ab_punkten"), Z(t, "fair"), Z(t, "umstritten"), Z(t, "unfair"), Z(t, "weniger_wichtig_mal"), G(t, "vergisst_nach_jahren"), G(t, "hoechstens_je_person"));
        t = d.GetProperty("freunde_des_betroffenen"); Weitererzaehlt = (Z(t, "schlecht_ab"), Z(t, "gut_ab"));
        t = d.GetProperty("entschuldigung"); Entschuldigung = (Z(t, "vertrauen_ab"), G(t, "wieder_nach_tagen"), Z(t, "nach_streit_ab"), G(t, "erste_nach_tagen"));
        WortGehalten = Zwei(d.GetProperty("wort_gehalten")); DurchIhnGescheitert = Zwei(d.GetProperty("gescheitert_durch_ihn")); AmWetterGescheitert = Zwei(d.GetProperty("am_wetter_gescheitert")); AlleInGefahr = Zwei(d.GetProperty("alle_in_gefahr")); RechtBehalten = Zwei(d.GetProperty("recht_behalten")); Entdeckt = Zwei(d.GetProperty("hochtraeger_entdeckt"));
        t = d.GetProperty("bekannte_hoechstens"); Hoechstens = (G(t, "andere"), G(t, "spieler"));
        ZerstrittenUnter = Z(d, "zerstritten_unter");
        t = d.GetProperty("ruf");
        foreach (var r in new[] { Partnerruf.LaesstLeuteZurueck, Partnerruf.Ruecksichtslos, Partnerruf.Egoistisch }) Schlechte[r] = new(Z(t.GetProperty(r.ToString()), "vertrauen"), G(t.GetProperty(r.ToString()), "mal"));
        GuterLeiter = (Z(t.GetProperty("GuterLeiter"), "vertrauen"), G(t.GetProperty("GuterLeiter"), "touren"));
        var z = t.GetProperty("Zuverlaessig"); Zuverlaessig = (Z(z, "vertrauen"), G(z, "touren"), G(z, "jahre_ohne_bruch"));
        Ruf = (G(t, "vergessen_nach_jahren"), Z(t, "szene_kennt_ab_ansehen"), Z(t, "mindestens_anteil"));
        z = t.GetProperty("anlass"); Rufanlass = (Z(z, "zurueckgelassen_vertrauen"), Z(z, "zurueckgelassen_sympathie"), Z(z, "ruecksichtslos_vertrauen"), Z(z, "egoistisch_vertrauen"));
    }

    // ---- Was man voneinander weiß (P305) --------------------------------------------------------------------------------------------------------

    public (int Partner, int Truppe, int Bekannte, int Mentor) KenntZumStart { get; private set; }
    /// <summary>So breit ist die Schätzung nach null, einer, zwei und drei Touren.</summary>
    public int[] Spanne { get; private set; } = Array.Empty<int>();
    public (int Stolz, int Bescheiden, int Jahre, int JeTour, int AlleAb) Einschaetzen { get; private set; }
    public (double Ueberall, int Vorliebe, int Auffaellig) Taten { get; private set; }
    /// <summary>Schwerer geht es in der Tabelle nicht, je Fähigkeit.</summary>
    public double[] HoechsteSchwere { get; } = Enumerable.Repeat(10.0, Begriffe.AnzahlFaehigkeiten).ToArray();
    public double OhneSeilNerven { get; private set; }

    private void LiesKennen(JsonElement d)
    {
        var s = d.GetProperty("zum_start_1963"); KenntZumStart = (G(s, "partner"), G(s, "truppe"), G(s, "bekannte"), G(s, "mentor"));
        Spanne = Enumerable.Range(0, 4).Select(i => G(d.GetProperty("spanne_nach_touren"), i.ToString(System.Globalization.CultureInfo.InvariantCulture))).ToArray();
        Einschaetzen = (G(d, "stolz_verschiebt"), G(d, "bescheiden_verschiebt"), G(d, "nach_jahren_ohne_tour_wieder_spanne_1"), G(d, "eigenschaften_je_tour"), G(d, "alle_eigenschaften_ab_touren"));
        var t = d.GetProperty("bekannte_taten"); Taten = (Z(t, "ueberall_bekannt_ab_schwere"), G(t, "vorliebe_ab_gleichen_taten"), G(t, "eigenschaften_ab_ruhm_300")); OhneSeilNerven = Z(t, "nerven_ohne_seil_plus");
        foreach (var p in d.GetProperty("hoechste_schwere").EnumerateObject()) HoechsteSchwere[(int)Faehig(p.Name)] = p.Value.GetDouble();
    }
    private static Faehigkeit Faehig(string deutsch) => deutsch switch { "Ausdauer" => Faehigkeit.Ausdauer, "Kraft" => Faehigkeit.Kraft, "Höhe" => Faehigkeit.Hoehe, "Überleben" => Faehigkeit.Ueberleben, "Führung" => Faehigkeit.Fuehrung, _ => throw new InvalidDataException("Fähigkeit " + deutsch) };

    // ---- Abende am selben Ort (P87) ----------------------------------------------------------------------------------------------------------

    private readonly List<(UInt128 A, UInt128 B)> _passt = new(), _gegen = new();
    private int _passtPunkt, _gegenPunkt, _feldPunkt, _geselligPunkt;
    private UInt128 _gesellig;
    private readonly int[] _jePunkt = new int[4];
    private readonly double[] _grenze = new double[4];
    public (double Chance, int Koennen) Klettergarten { get; private set; }
    public (double NahMal, int Zeltplatz, int[] Garten) Abende { get; private set; }
    /// <summary>So viele Abende mehr brauchen Verschlossene, bis sie jemanden mögen (P297).</summary>
    public double VerschlossenMal { get; private set; }

    private void LiesAbende(JsonElement d, JsonElement eigene)
    {
        var g = d.GetProperty("gleichzeitig_dort");
        foreach (var x in g.GetProperty("passt_gleich").EnumerateArray()) _passt.Add((Bit(x.GetString()!), Bit(x.GetString()!)));
        foreach (var x in g.GetProperty("passt_paar").EnumerateArray()) _passt.Add((Bit(x[0].GetString()!), Bit(x[1].GetString()!)));
        foreach (var x in g.GetProperty("gegensatz").EnumerateArray()) _gegen.Add((Bit(x[0].GetString()!), Bit(x[1].GetString()!)));
        foreach (var x in g.GetProperty("gegensatz_gleich").EnumerateArray()) _gegen.Add((Bit(x.GetString()!), Bit(x.GetString()!)));
        var p = g.GetProperty("punkte");
        (_passtPunkt, _gegenPunkt, _feldPunkt, _geselligPunkt, _gesellig) = (G(p, "passendes_paar"), G(p, "gegensatz"), G(p, "gleicher_schwerpunkt"), G(p, "einer_gesellig_ohne_gegensatz"), Bit("gesellig"));
        foreach (var w in Enum.GetValues<Wellenlaenge>())
        {
            string n = w switch { Wellenlaenge.Nerven => "gegensatz", Wellenlaenge.HaltSo => "weder_noch", Wellenlaenge.Gut => "passt_einfach", _ => "passt_mehrfach" };
            (_jePunkt[(int)w], _grenze[(int)w]) = (G(g.GetProperty("abende_je_punkt"), n), Z(g.GetProperty("grenze_sympathie"), n));
        }
        var k = d.GetProperty("klettergarten"); Klettergarten = (Z(k, "chance_je_tag"), G(k, "koennen_abstand_hoechstens"));
        var a = eigene.GetProperty("abende"); var t = a.GetProperty("klettergarten_tage_im_jahr");
        Abende = (Z(a, "nah_mal"), G(a, "zeltplatz_je_tour"), Enum.GetNames<Bedeutung>().Select(n => G(t, n)).ToArray());
    }

    private static bool Trifft((UInt128 A, UInt128 B) p, UInt128 x, UInt128 y) => (x & p.A) != 0 && (y & p.B) != 0 || (x & p.B) != 0 && (y & p.A) != 0;
    /// <summary>Gegensätze im Charakter (P94), beim Kennenlernen zählen auch zwei Wetteifernde dazu.</summary>
    public int Gegensaetze(UInt128 x, UInt128 y) { int n = 0; foreach (var p in _gegen) if (Trifft(p, x, y)) n++; return n; }
    public int Passende(UInt128 x, UInt128 y) { int n = 0; foreach (var p in _passt) if (Trifft(p, x, y)) n++; return n; }

    /// <summary>Wie zwei miteinander auskommen, die sich nur abends sehen.</summary>
    public Wellenlaenge Passen(UInt128 x, UInt128 y, bool gleichesFeld)
    {
        int gegen = Gegensaetze(x, y);
        int s = (gleichesFeld ? _feldPunkt : 0) + _passtPunkt * Passende(x, y) + _gegenPunkt * gegen;
        if (gegen == 0 && ((x & _gesellig) != 0) != ((y & _gesellig) != 0)) s += _geselligPunkt;
        return s < 0 ? Wellenlaenge.Nerven : s == 0 ? Wellenlaenge.HaltSo : s == 1 ? Wellenlaenge.Gut : Wellenlaenge.Eine;
    }

    /// <summary>Neue Sympathie nach so vielen Abenden. Wer durch Touren schon höher oder tiefer steht, bleibt dort.</summary>
    public double NachAbenden(Wellenlaenge w, double sympathie, double abende)
    {
        double p = abende / _jePunkt[(int)w], g = _grenze[(int)w];
        return w == Wellenlaenge.Nerven ? Math.Min(sympathie, Math.Max(g, sympathie - p)) : Math.Max(sympathie, Math.Min(g, sympathie + p));
    }
}

/// <summary>Wie zwei sich verstehen, die sich abends in der Hütte, im Basislager oder auf dem Zeltplatz sehen (P87).</summary>
internal enum Wellenlaenge : byte { Nerven, HaltSo, Gut, Eine }
