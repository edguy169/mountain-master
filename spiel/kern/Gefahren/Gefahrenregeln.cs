using System.Text.Json;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Gefahren;

/// <summary>Zustand einer Wechte (P114).</summary>
public enum Wechtenzustand : byte { Fest, Frisch, Weich, Durchgeweicht }

/// <summary>Wie tief jemand unter der Lawine liegt (P72).</summary>
public enum Verschuettung : byte { Obenauf, Teilweise, Flach, Tief }

/// <summary>Alle Zahlen aus daten/gefahren.json mit den kleinen Formeln dazu (P101 bis P104, P111 bis P114). Wie oft an einem Feld etwas herunterkommt, steht in der Karte.</summary>
public sealed class Gefahrenregeln
{
    // Lawine
    private readonly double[] _loest, _selbst;
    private readonly double[] _auslauf;
    private readonly Bewegung.Stufen _steil;
    public double HangM { get; }
    public double SchnellMal { get; }
    public double UeberWandTot { get; }
    public double SchneeAb { get; }
    public (double Leicht, double Schwer, double Tot) Mitgerissen { get; }
    public double[] Verschuettet { get; }
    public double[] AlleinHeraus { get; }
    private readonly Tabelle _lebt;
    private readonly Dictionary<string, double[][]> _graben;
    public double SuchgeraetFaelltAus { get; }
    /// <summary>Kleine Lawinen (LAWINEN L4). Auslauf als Höhe durch Strecke, Chancen je Hang und Tag.</summary>
    public (double Normal, double Viel, double NeuAb, double AbGrad, double SchneeAb, double Auslauf, double ReisstAbGrad, double ReisstMit, double Leicht, double HoertBisM, int Meldungen) Klein { get; }
    // Eis und Steine
    public double Voll { get; }
    public double VollTot { get; }
    private readonly Bewegung.Stufen _rand;
    public double SteinKarte { get; } public double SeracKarte { get; } public double FruehGehenAb { get; }
    public double SonneGrad { get; } public double SonneNachlauf { get; } public double NachmittagAnteil { get; } public double SchmelzeVoll { get; } public double BewoelktMal { get; } public double EisFest { get; } public double EisDazu { get; } public double SchneeFest { get; } public double SchneeDazu { get; }
    public double SteinGefroren { get; }
    public double SteinNachmittag { get; }
    public double NachmittagVon { get; }
    public double NachmittagBis { get; }
    /// <summary>So viele Meter liegen zwischen zwei Leuten: zusammen, am Seil und mit Abstand (LAWINEN L5).</summary>
    public double AbstandLose { get; }
    public double AbstandSeil { get; }
    public double AbstandWeit { get; }
    /// <summary>So oft löst der Erste die Lawine aus, sonst einer der anderen.</summary>
    public double ErsterLoest { get; }
    private readonly double[] _oben, _seite, _begleiter;
    /// <summary>So viele Meter über der Bruchstelle geht der Schnee noch mit.</summary>
    public double BruchOben(Lawinenstufe s) => _oben[(int)s];
    /// <summary>So viele Meter zu jeder Seite.</summary>
    public double BruchSeite(Lawinenstufe s) => _seite[(int)s] is > 0 and var m ? m : double.PositiveInfinity;
    /// <summary>Im Hintergrund: Trifft sie einen, dann so oft auch jeden seiner Begleiter.</summary>
    public double Begleiter(Lawinenstufe s) => _begleiter[(int)s];
    public double SteinTot { get; }
    public double SteinLeichtFaellt { get; }
    public double ObenMal { get; }
    public double ObenM { get; }
    public double ObenSeitlichM { get; }
    public double ObenSeitlichJeM { get; }
    public double UeberlebtSchwer { get; }
    // Spalten
    private readonly double[] _spalte, _vermieden, _seilHaelt;
    public double SpalteGefroren { get; }
    public double SpalteWeich { get; }
    public double SpalteSpur { get; }
    public double SchlechteSicht { get; }
    public double SeilTiefe { get; }
    public double PartnerMit { get; }
    public (double Meter, double Anteil)[] Tiefen { get; }
    private readonly Tabelle _tot, _schwer, _leicht;
    public Spaltenrettung Rettung { get; }
    // Wechten
    private readonly double[] _wechte, _wechteZustand, _wechteSelbst, _wechteGroesse;
    public double WechteErkannt { get; }
    public int WarmeTage { get; }
    public int WechteRueckblick { get; }
    public double WechtePartner { get; }
    public double WechteBeide { get; }
    public double WechteMittelTot { get; }

    /// <summary>Erkannte Gefahr trifft nur so oft, und für welche Risikoeinschätzung die Werte der Karten gelten.</summary>
    public double[] ErkanntMal { get; }
    public double VergleichRisiko { get; }
    public double ObenAb { get; }
    public double ObenJePunktMal { get; }
    public Gefahrenregeln(JsonElement d)
    {
        static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
        static double[] L(JsonElement e, string n) => e.GetProperty(n).EnumerateArray().Select(x => x.GetDouble()).ToArray();
        var l = d.GetProperty("lawine");
        _loest = L(l, "ausgeloest_je_querung"); _selbst = L(l, "von_selbst_je_tag"); HangM = Z(l, "hang_m"); _steil = new(l.GetProperty("steilheit_mal")); SchnellMal = Z(l, "schnell_mal"); UeberWandTot = Z(l, "ueber_wand_tot"); SchneeAb = Z(l, "schnee_ab_cm"); _auslauf = L(l, "auslauf_grad").Select(x => Math.Tan(x * Math.PI / 180)).ToArray();
        var m = l.GetProperty("mitgerissen"); Mitgerissen = (Z(m, "leicht"), Z(m, "schwer"), Z(m, "tot")); Verschuettet = L(l.GetProperty("verschuettet"), "anteile"); AlleinHeraus = L(l, "allein_heraus"); _lebt = new Tabelle(l.GetProperty("ueberleben_minuten"));
        _graben = l.GetProperty("graben_minuten").EnumerateObject().Where(p => p.Name != "_").ToDictionary(p => p.Name, p => p.Value.EnumerateArray().Select(x => new[] { x[0].GetDouble(), x[1].GetDouble() }).ToArray(), StringComparer.Ordinal);
        SuchgeraetFaelltAus = Z(l, "suchgeraet_angeschlagen_faellt_aus");
        var au = l.GetProperty("aufstellung"); AbstandLose = Z(au, "zusammen_m"); AbstandSeil = Z(au, "am_seil_m"); AbstandWeit = Z(au, "mit_abstand_m"); ErsterLoest = Z(au, "erster_loest"); _oben = L(au, "bruch_oben_m"); _seite = L(au, "bruch_seite_m"); _begleiter = L(au, "begleiter");
        var kl = d.GetProperty("klein"); Klein = (Z(kl, "je_hang_und_tag"), Z(kl, "viel"), Z(kl, "viel_ab_neuschnee_cm"), Z(kl, "ab_grad"), Z(kl, "schnee_ab_cm"), Math.Tan(Z(kl, "auslauf_grad") * Math.PI / 180), Z(kl, "reisst_ab_grad"), Z(kl, "reisst_mit"), Z(kl, "leicht"), Z(kl, "hoert_bis_m"), (int)Z(kl, "meldungen_am_tag"));
        var sm = d.GetProperty("schmelze"); SonneGrad = Z(sm, "sonne_grad"); SonneNachlauf = Z(sm, "sonne_nachlauf_stunden"); NachmittagAnteil = Z(sm, "nachmittag_anteil"); SchmelzeVoll = Z(sm, "voll_ab_grad"); BewoelktMal = Z(sm, "bewoelkt_mal"); EisFest = Z(sm, "eis_fest"); EisDazu = Z(sm, "eis_dazu"); SchneeFest = Z(sm, "schnee_fest"); SchneeDazu = Z(sm, "schnee_dazu");
        var s = d.GetProperty("serac"); Voll = Z(s, "voll"); VollTot = Z(s, "voll_tot"); SeracKarte = Z(s, "karte_mal"); FruehGehenAb = Z(s, "frueh_gehen_ab"); _rand = new(s.GetProperty("rand_tot"));
        s = d.GetProperty("stein"); SteinKarte = Z(s, "karte_mal"); SteinGefroren = Z(s, "gefroren_mal"); SteinNachmittag = Z(s, "nachmittag_mal"); (NachmittagVon, NachmittagBis) = (L(s, "nachmittag")[0], L(s, "nachmittag")[1]); SteinTot = Z(s, "tot"); SteinLeichtFaellt = Z(s, "ohne_seil_leicht_faellt");
        var o = s.GetProperty("von_oben"); ObenMal = Z(o, "mal"); ObenM = Z(o, "hoechstens_m"); ObenSeitlichM = Z(o, "seitlich_m"); ObenSeitlichJeM = Z(o, "seitlich_je_m");
        UeberlebtSchwer = Z(d, "ueberlebt_schwer");
        s = d.GetProperty("erkennen"); ErkanntMal = L(s, "getroffen_mal"); VergleichRisiko = Z(s, "vergleich_risiko"); ObenAb = Z(s, "oben_ab"); ObenJePunktMal = Z(s, "oben_je_punkt_mal");
        s = d.GetProperty("spalten"); _spalte = L(s, "je_100_m"); _vermieden = L(s, "hoechstens_vermieden"); SpalteGefroren = Z(s, "gefroren_mal"); SpalteWeich = Z(s, "weich_mal"); SpalteSpur = Z(s, "in_der_spur_mal"); SchlechteSicht = Z(s, "schlechte_sicht_erkennt_mal");
        _seilHaelt = new[] { Z(s.GetProperty("seil_haelt"), "2"), Z(s.GetProperty("seil_haelt"), "3"), Z(s.GetProperty("seil_haelt"), "4") }; SeilTiefe = Z(s, "seil_tiefe_m"); PartnerMit = Z(s, "reisst_partner_mit");
        Tiefen = s.GetProperty("tiefe").EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble())).ToArray();
        var f = s.GetProperty("folge").EnumerateObject().Where(p => p.Name != "_").Select(p => (M: double.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), W: p.Value.EnumerateArray().Select(x => x.GetDouble()).ToArray())).OrderBy(p => p.M).ToArray();
        Tabelle T(int i) => new(f.Select(p => p.M).ToArray(), f.Select(p => p.W[i]).ToArray());
        _tot = T(0); _schwer = T(1); _leicht = T(2); Rettung = new Spaltenrettung(s);
        s = d.GetProperty("wechten"); _wechte = L(s, "je_100_m"); WechteErkannt = Z(s, "erkannt_oder_spur_mal"); _wechteZustand = L(s, "zustand_mal"); _wechteSelbst = L(s, "von_selbst_je_tag"); WechteBreite = (L(s, "abbruch_breite_m")[0] / 100, L(s, "abbruch_breite_m")[1] / 100); _wechteGroesse = L(s, "von_selbst_groesse_mal"); WarmeTage = (int)Z(s, "warme_tage"); WechteRueckblick = (int)Z(s, "rueckblick_tage");
        WechtePartner = Z(s, "partner_haelt"); WechteBeide = Z(s, "gross_reisst_beide_mit"); WechteMittelTot = Z(s, "mittel_tot_mal");
    }

    /// <summary>Chance, dass man selbst eine auslöst, für so viele Meter in einem Hang von 280 m (P101).</summary>
    public double LoestAus(Lawinenstufe stufe, double grad, double meter, bool schnell) => _loest[(int)stufe] * _steil[grad] * meter / HangM * (schnell ? SchnellMal : 1);
    /// <summary>So steil muss die Linie vom Anfang der Lawine bis zu einem Feld fallen, damit sie dort noch ankommt, als Höhe durch Strecke.</summary>
    public double Auslauf(Lawinenstufe stufe) => _auslauf[(int)stufe];
    /// <summary>Chance je Tag und Hang, dass von selbst eine kommt.</summary>
    public double VonSelbst(Lawinenstufe stufe) => _selbst[(int)stufe];
    /// <summary>So viele leben noch, wenn der Kopf nach so vielen Minuten frei ist.</summary>
    public double Lebt(double minuten) => _lebt[minuten];
    /// <summary>Minuten bis zum Ausgraben. <paramref name="suchgeraet"/> ist das Modell, das beide dabeihaben, null heißt mit Stangen suchen.</summary>
    public double Graben(string? suchgeraet, int helfer, bool tief) => _graben[suchgeraet ?? "stangen"][helfer >= 2 ? 0 : 1][tief ? 1 : 0];
    /// <summary>Tot am Rand eines Eisschlags, nach Steilheit.</summary>
    public double RandTot(double grad) => _rand[grad];

    /// <summary>Chance je 100 m, in eine Spalte zu fallen, für den, der vorn geht (P112). <paramref name="erkennt"/> kommt aus der Risikoeinschätzung.</summary>
    public double Spalte(int stufe, double erkennt) => stufe <= 0 ? 0 : _spalte[Math.Min(stufe, 3) - 1] * (1 - _vermieden[Math.Min(stufe, 3) - 1] * erkennt);
    public double SeilHaelt(int leute) => leute < 2 ? 0 : _seilHaelt[Math.Min(leute, 4) - 2];
    /// <summary>Tot, schwer, leicht nach einem Sturz so tief in eine Spalte.</summary>
    public (double Tot, double Schwer, double Leicht) Spaltensturz(double meter) => (_tot[meter], _schwer[meter], _leicht[meter]);

    /// <summary>Chance je 100 m, dass die Wechte unter einem bricht. Größe 1 klein bis 3 groß.</summary>
    public double Wechte(int groesse, Wechtenzustand z, bool erkanntOderSpur) => groesse <= 0 ? 0 : _wechte[groesse - 1] * _wechteZustand[(int)z] * (erkanntOderSpur ? WechteErkannt : 1);
    /// <summary>Welcher Teil von 100 m Grat bei einem Abbruch fällt, mittel und groß.</summary>
    public (double Mittel, double Gross) WechteBreite { get; }
    public double WechteBricht(int groesse, Wechtenzustand z) => groesse <= 0 ? 0 : _wechteSelbst[(int)z] * _wechteGroesse[groesse - 1];
}

/// <summary>Wege aus der Spalte (P113).</summary>
public sealed class Spaltenrettung
{
    public readonly double MehrereStunden, PartnerWert, PartnerUeberleben, PartnerKraft, PartnerStunden, SeilWert, SeilUeberleben, SeilKraft, SeilStunden, AusgangJePunkt, AusgangHoechstens, AusgangLeicht, AusgangSchwer, AusgangStunden, KletternEis, KletternKraft, KletternJeVersuch, KletternStunden;
    public readonly int Versuche;
    public readonly (int Wert, double Anteil)[] Waende;
    private readonly Bewegung.Stufen _dunkel;
    internal Spaltenrettung(JsonElement s)
    {
        static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
        MehrereStunden = Z(s, "ziehen_zu_mehreren_stunden");
        var p = s.GetProperty("partner_zieht"); (PartnerWert, PartnerUeberleben, PartnerKraft, PartnerStunden) = (Z(p, "wert"), Z(p, "ueberleben"), Z(p, "kraft"), Z(p, "stunden"));
        p = s.GetProperty("selbst_am_seil"); (SeilWert, SeilUeberleben, SeilKraft, SeilStunden) = (Z(p, "wert"), Z(p, "ueberleben"), Z(p, "kraft"), Z(p, "stunden"));
        p = s.GetProperty("ausgang"); (AusgangJePunkt, AusgangHoechstens, AusgangLeicht, AusgangSchwer, AusgangStunden) = (Z(p, "je_punkt_ueberleben"), Z(p, "hoechstens"), Z(p, "leicht_mal"), Z(p, "schwer_mal"), Z(p, "stunden"));
        p = s.GetProperty("klettern"); (KletternEis, KletternKraft, KletternJeVersuch, KletternStunden) = (Z(p, "eis"), Z(p, "kraft"), Z(p, "je_versuch"), Z(p, "stunden")); Versuche = (int)Z(p, "versuche"); _dunkel = new(p.GetProperty("dunkel"));
        Waende = p.GetProperty("waende").EnumerateArray().Select(x => (x[0].GetInt32(), x[1].GetDouble())).ToArray();
    }
    public double Dunkel(double tiefe) => _dunkel[tiefe];
}
