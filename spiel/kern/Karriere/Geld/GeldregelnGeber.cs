using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Geld;

/// <summary>Ein Geldgeber aus daten/geld.json mit allem, was sich nie ändert.</summary>
public sealed record Geberangabe(string Id, string Art, string Land, string Groesse, Foerderziel Ziele, string Name, int Ab, int Bis, IReadOnlyList<string> Laender, int TauschAb, Foerderziel TauschZiele)
{
    public bool Gibt(int jahr) => jahr >= Ab && jahr <= Bis;
    public Foerderziel ZieleIm(int jahr) => jahr >= TauschAb ? TauschZiele : Ziele;
    public Geberart Geberart => Art switch { "verein" => Geberart.Verein, "stiftung" => Geberart.Stiftung, "firma" => Geberart.Firma, "staat" => Geberart.Staat, _ => Geberart.Foerderer };
    public bool FuerLeute => Art is "foerderer" or "ministerium" or "firma";
}

public sealed partial class Geldregeln
{
    public IReadOnlyList<Geberangabe> Geber { get; private set; } = null!;
    private readonly Dictionary<string, Geberangabe> _geber = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _bergwert = new(StringComparer.Ordinal);
    internal HashSet<string> MagKeineAuftritte { get; private set; } = null!;

    partial void LiesGeber()
    {
        var l = new List<Geberangabe>();
        foreach (var g in D.GetProperty("geber").EnumerateArray())
        {
            string T(string n) => g.TryGetProperty(n, out var x) && x.ValueKind == JsonValueKind.String ? x.GetString()! : "";
            bool tausch = g.TryGetProperty("tausch", out var t);
            l.Add(new Geberangabe(T("id"), T("art"), T("land"), T("groesse"), Ziele(g.GetProperty("schwerpunkte")), T("name"), g.GetProperty("ab").GetInt32(), g.GetProperty("bis").ValueKind == JsonValueKind.Number ? g.GetProperty("bis").GetInt32() : 9999,
                g.TryGetProperty("laender", out var ls) ? ls.EnumerateArray().Select(x => x.GetString()!).ToArray() : Array.Empty<string>(), tausch ? t.GetProperty("ab").GetInt32() : 9999, tausch ? Ziele(t.GetProperty("schwerpunkte")) : Foerderziel.Keins));
        }
        Geber = l;
        foreach (var g in l) _geber.Add(g.Id, g);
        foreach (var b in _r.Daten["bergwerte"].GetProperty("ziele").EnumerateArray()) _bergwert[b.GetProperty("ziel").GetString()!] = b.GetProperty("bergwert").GetInt32();
        MagKeineAuftritte = Menge(_r.Daten["geld_auftreiben"].GetProperty("angebote").GetProperty("mag_das_nicht"));

        static Foerderziel Ziele(JsonElement e) => e.EnumerateArray().Aggregate(Foerderziel.Keins, (z, x) => z | Ziel(x.GetString()!));
    }

    internal static Foerderziel Ziel(string name) => name switch
    {
        "Talente" => Foerderziel.Talente, "Alpen" => Foerderziel.Alpen, "Höhe" => Foerderziel.Hoehe, "Große Wände" => Foerderziel.GrosseWaende, "Neues" => Foerderziel.Neues, "Sauberer Stil" => Foerderziel.SaubererStil, "Frauen" => Foerderziel.Frauen,
        _ => throw new InvalidDataException("Schwerpunkt " + name),
    };

    internal Geberangabe Gib(string id) => _geber.TryGetValue(id, out var g) ? g : throw new KeyNotFoundException("Diesen Geldgeber gibt es nicht: " + id);

    /// <summary>Wie berühmt ein Berg ist, 5 bis 100 (P127).</summary>
    public int Bergwert(string ziel) => _bergwert.GetValueOrDefault(ziel, 5);

    // ---- Stiftungen (P252), wie in stiftung_probe ---------------------------------------------------------------------------------------

    private JsonElement St => _r.Daten["geld_auftreiben"].GetProperty("stiftungen");
    /// <summary>Der Anteil an den Kosten: das halbe Budget geteilt durch alles, was beantragt ist, 10 bis 30 %.</summary>
    public double Stiftungsanteil(double beantragt) => Math.Clamp(St.GetProperty("budget_im_jahr").GetDouble() / 2 / Math.Max(1, beantragt), St.GetProperty("anteil")[0].GetDouble(), St.GetProperty("anteil")[1].GetDouble());
    public int Zuschuss(double kosten, double beantragt) => (int)Math.Round(Math.Min(St.GetProperty("hoechstens").GetDouble(), kosten * Stiftungsanteil(beantragt)));
    public double Stiftungsbudget => St.GetProperty("budget_im_jahr").GetDouble() / 2;
    public int ZuWeitAb => St.GetProperty("nein").GetProperty("zu_weit_ab_schritten").GetInt32();

    /// <summary>Wie viele Schritte ein Ziel über dem liegt, was jemand schon geschafft hat (P216), wie in ziele_probe.</summary>
    public int Schritte(int kannStufe, double warHoch, int stufe, double hoehe, bool erstesMal, bool niemand)
    {
        var s = _r.Daten["ziele"].GetProperty("schritte");
        return Math.Max(0, stufe - kannStufe) * s.GetProperty("je_stufe").GetInt32() + Math.Max(0, (int)((hoehe - warHoch) / 1000)) * s.GetProperty("je_1000_m").GetInt32() + (erstesMal ? s.GetProperty("je_erstes_mal").GetInt32() : 0) + (niemand ? s.GetProperty("noch_niemand").GetInt32() : 0);
    }

    // ---- Was eine Geschichte wert ist (P143) ----------------------------------------------------------------------------------------------

    private JsonElement Ge => D.GetProperty("geschichte");
    /// <summary>10 M mal Ruhm und 20 M mal Geschichte.</summary>
    public double WertDerTour(double ruhm, double geschichte) => Ge.GetProperty("ruhm_mal").GetDouble() * ruhm + Ge.GetProperty("punkte_mal").GetDouble() * geschichte;
    /// <summary>Ein Rekord zählt wie beim Ruhm Berg mal Rekord, ein Drama Berg mal 2 obendrauf, ein Gipfel ohne Rekord Berg mal ein halb.</summary>
    public double Geschichte(int bergwert, double rekord, bool drama, bool gipfel) => bergwert * ((rekord > 0 ? rekord : gipfel ? Ge.GetProperty("gipfel_ohne_rekord").GetDouble() : 0) + (drama ? Ge.GetProperty("drama").GetDouble() : 0));
    public double Medienanteil(Medium m) => m switch { Medium.Buch => 1, Medium.Film => Ge.GetProperty("film").GetDouble(), _ => Ge.GetProperty("exklusiv").GetDouble() };
    public double Vortragshonorar(double wert) => wert * Ge.GetProperty("vortrag").GetDouble();
    public double Interviewgeld(double wert) => wert * Ge.GetProperty("interviews").GetDouble();
    /// <summary>Wie gut ein Buch oder Film ankommt, weiß vorher niemand (P143).</summary>
    public double Ankommen(double wurf) { double s = 0; foreach (var a in Ge.GetProperty("ankommen").EnumerateArray()) if (wurf < (s += a[0].GetDouble())) return a[1].GetDouble(); return 1; }
    /// <summary>Welcher Teil vom vollen Filmwert übrig bleibt, je nachdem, wie weit jemand gefilmt hat (P144).</summary>
    public double Filmanteil(bool gipfel, bool letztesLager, bool kameramann) =>
        Ge.GetProperty("gefilmt").GetProperty(gipfel ? kameramann ? "gipfel_kameramann" : "gipfel_selbst" : letztesLager ? "letztes_lager" : "basislager").GetDouble();

    // ---- Rechte (P294), wie in rechte_probe -----------------------------------------------------------------------------------------------

    private JsonElement Er => _r.Daten["erzaehlen"];
    /// <summary>Was ein Leiter normalerweise nimmt: vorab verkauft alles für sich, sonst je nach Charakter eine Stufe strenger oder lockerer.</summary>
    public Rechtestufe NormaleRechte(Kletterer leiter, bool vorabVerkauft, bool freunde)
    {
        if (vorabVerkauft) return Rechtestufe.AllesDemLeiter;
        var r = Er.GetProperty("rechte");
        int s = (freunde ? 0 : 1) + (Zahl(leiter, Menge(r.GetProperty("strenger"))) > 0 ? 1 : 0) - (Zahl(leiter, Menge(r.GetProperty("lockerer"))) > 0 ? 1 : 0);
        return (Rechtestufe)Math.Clamp(s, 0, 2);
    }
    public static bool Erlaubt(Rechtestufe s, Vermarktung was, int volleJahre) => s == Rechtestufe.JederAlles || s == Rechtestufe.ErstDerLeiter && (was == Vermarktung.Interviews || volleJahre >= 1);
    public bool RechteSindIhmWichtig(Kletterer k, bool lebtDavon) => lebtDavon || Hat(k, "stolz") || Hat(k, "ehrgeizig");

    /// <summary>Er macht es, wenn die Versuchung größer ist als Anstand und Schwere (P240).</summary>
    public bool Veroeffentlicht(Kletterer k, double sympathie, bool lebenstraum, bool grossesProjekt, bool obenOderDrama, bool lebtDavon)
    {
        var t = Er.GetProperty("trickst");
        double anstand = t.GetProperty("anstand").GetProperty("immer").GetDouble() + (sympathie - 50) / 5, versuchung = 0;
        foreach (var p in t.GetProperty("anstand").EnumerateObject()) if (_zug.ContainsKey(p.Name) && Hat(k, p.Name)) anstand += p.Value.GetDouble();
        var v = t.GetProperty("versuchung");
        if (lebenstraum) versuchung += v.GetProperty("traum").GetDouble(); else if (grossesProjekt) versuchung += v.GetProperty("gross").GetDouble();
        if (obenOderDrama) versuchung += 10;
        if (lebtDavon) versuchung += 10;
        foreach (string z in new[] { "wetteifernd", "ehrgeizig", "stolz" }) if (Hat(k, z)) versuchung += v.GetProperty(z).GetDouble();
        foreach (var p in t.GetProperty("versuchung_nur_veroeffentlichen").EnumerateObject()) if (_zug.ContainsKey(p.Name) && Hat(k, p.Name)) versuchung += p.Value.GetDouble();
        return versuchung > anstand + t.GetProperty("schwere").GetProperty("trotzdem veröffentlichen").GetDouble();
    }

    // ---- Schwerpunkte (P150) ------------------------------------------------------------------------------------------------------------------

    /// <summary>Passt jemand vom Charakter und Können her? Ein passendes Merkmal genügt, ein gegenteiliges schließt aus.</summary>
    /// <param name="schonGemacht">Solche Touren stehen schon in seiner Chronik.</param>
    public bool Passt(Kletterer k, Foerderziel ziel, int alter, int jahr, Foerderziel schonGemacht, bool nurChronik)
    {
        bool gemacht = (schonGemacht & ziel) != 0;
        bool M(string z) => Hat(k, z);
        switch (ziel)
        {
            case Foerderziel.Talente: return alter < D.GetProperty("foerderer").GetProperty("talente_schluss").GetInt32() - 1;
            case Foerderziel.Frauen: return k.Frau && jahr >= 1980;
        }
        if (nurChronik) return gemacht;
        return ziel switch
        {
            Foerderziel.Alpen => gemacht || M("Mag Alpen"),
            Foerderziel.Hoehe => !M("nur fels") && (gemacht || M("Mag große Höhe") || M("Mag Himalaya") || k.Schwerpunkt == Schwerpunkt.Hoehe),
            Foerderziel.GrosseWaende => !M("Nie Bigwall") && (gemacht || M("Mag Bigwall") || M("felskletterer") || M("nur fels") || k.Schwerpunkt == Schwerpunkt.FelsBigWall),
            Foerderziel.Neues => gemacht || M("visionär") || M("abenteuerlustig"),
            Foerderziel.SaubererStil => !M("Mag Belagerung") && (gemacht || M("Mag Alpinstil") || M("Mag allein") || M("Mag frei allein")),
            _ => false,
        };
    }

    /// <summary>Die Stufe bei einer Firma aus der Szene (P157), nichts unter Ansehen 300.</summary>
    public (int Fixum, int Beitrag, int VonJahre, int BisJahre)? Szenestufe(double ansehen)
    {
        (int, int, int, int)? s = null;
        foreach (var x in D.GetProperty("firma").GetProperty("szene").EnumerateArray()) if (ansehen >= x.GetProperty("ab").GetInt32()) s = (x.GetProperty("fixum").GetInt32(), x.GetProperty("beitrag").GetInt32(), x.GetProperty("jahre")[0].GetInt32(), x.GetProperty("jahre")[1].GetInt32());
        return s;
    }
}
