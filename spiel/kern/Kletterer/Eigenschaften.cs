using System.Text.Json;

namespace MountainMaster.Kern;

/// <summary>Eine Eigenschaft oder Vorliebe. <see cref="Nr"/> gilt nur im laufenden Spiel, gespeichert wird <see cref="Code"/>.</summary>
public sealed record Eigenschaft(byte Nr, EigenschaftArt Art, string NameInDaten, string Code);

/// <summary>
/// Alle Eigenschaften mit Gegensätzen und Gewichten (P206, P208). Wird einmal aus daten/ aufgebaut, danach wird nur noch
/// nachgeschlagen. Die Reihenfolge ist die der Datei, denn der Würfel zieht wie in Python der Reihe nach.
/// </summary>
public sealed class Eigenschaften
{
    private const int Arten = 5;
    private static readonly string[] ArtInDaten = { "Körper", "Charakter", "Macht nie", "Mag", "Mag eine Gegend" };

    private readonly Eigenschaft[] _alle;
    private readonly Dictionary<string, Eigenschaft> _nachCode;
    private readonly Eigenschaft[][] _wuerfelbar = new Eigenschaft[Arten][];
    private readonly double[][] _grund = new double[Arten][];
    private readonly (int[] Zahlen, double[] Gewichte)[] _anzahl = new (int[], double[])[Arten];
    private readonly UInt128[] _schliesstAus;
    private readonly double[,] _mal;
    private readonly Dictionary<string, double[]> _jeRegion = new(StringComparer.Ordinal);
    private readonly double[][] _jeTalent;
    private readonly Dictionary<string, double[]> _talentJeRegion = new(StringComparer.Ordinal);
    private readonly UInt128 _nurFels;

    public IReadOnlyList<Eigenschaft> Alle => _alle;
    public IReadOnlyCollection<string> Regionen => _talentJeRegion.Keys;

    public Eigenschaften(JsonElement verteilung, JsonElement kuerzel)
    {
        var alle = new List<Eigenschaft>();
        var nachName = new Dictionary<string, Eigenschaft>(StringComparer.Ordinal);
        for (int art = 0; art < Arten; art++)
        {
            var liste = new List<Eigenschaft>();
            var gewichte = new List<double>();
            foreach (var p in verteilung.GetProperty("grundgewicht").GetProperty(ArtInDaten[art]).EnumerateObject())
            {
                var e = new Eigenschaft((byte)alle.Count, (EigenschaftArt)art, p.Name, CodeAus(kuerzel, (EigenschaftArt)art, p.Name));
                alle.Add(e); liste.Add(e); nachName.Add(p.Name, e); gewichte.Add(p.Value.GetDouble());
            }
            _wuerfelbar[art] = liste.ToArray();
            _grund[art] = gewichte.ToArray();
            var anzahl = verteilung.GetProperty("anzahl").GetProperty(ArtInDaten[art]).EnumerateObject().ToList();
            _anzahl[art] = (anzahl.Select(p => int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture)).ToArray(), anzahl.Select(p => p.Value.GetDouble()).ToArray());
        }
        // Was es gibt, aber nie gewürfelt wird (etwa "klettert nicht" bei Organisatoren), kommt hinten dazu.
        foreach (var p in kuerzel.GetProperty("macht_nie").EnumerateObject())
        {
            string code = p.Value.GetString()!;
            if (alle.All(e => e.Code != code)) alle.Add(new Eigenschaft((byte)alle.Count, EigenschaftArt.MachtNie, "Nie " + p.Name, code));
        }
        if (alle.Count > 128) throw new InvalidDataException("mehr als 128 Eigenschaften");
        _alle = alle.ToArray();
        _nachCode = _alle.ToDictionary(e => e.Code, StringComparer.Ordinal);

        _schliesstAus = new UInt128[_alle.Length];
        foreach (var paar in verteilung.GetProperty("schliesst_aus").EnumerateArray())
        {
            var a = nachName[paar[0].GetString()!];
            var b = nachName[paar[1].GetString()!];
            _schliesstAus[a.Nr] |= Bit(b.Nr);
            _schliesstAus[b.Nr] |= Bit(a.Nr);
        }

        _mal = new double[_alle.Length, _alle.Length];
        for (int i = 0; i < _alle.Length; i++)
            for (int j = 0; j < _alle.Length; j++) _mal[i, j] = 1.0;
        foreach (var x in verteilung.GetProperty("wirkt_auf").EnumerateArray())
        {
            var a = nachName[x[0].GetString()!];
            var b = nachName[x[1].GetString()!];
            _mal[a.Nr, b.Nr] = _mal[b.Nr, a.Nr] = x[2].GetDouble();
        }

        double[] Faktoren(JsonElement quelle)
        {
            var f = new double[_alle.Length];
            Array.Fill(f, 1.0);
            foreach (var p in quelle.EnumerateObject()) f[nachName[p.Name].Nr] = p.Value.GetDouble();
            return f;
        }
        foreach (var p in verteilung.GetProperty("region_wirkt").EnumerateObject()) _jeRegion[p.Name] = Faktoren(p.Value);
        _jeTalent = Begriffe.SchwerpunktInDaten.Select(n => Faktoren(verteilung.GetProperty("talent_wirkt").GetProperty(n))).ToArray();
        foreach (var p in verteilung.GetProperty("talent_je_region").EnumerateObject())
            _talentJeRegion[p.Name] = Begriffe.SchwerpunktInDaten.Select(n => p.Value.GetProperty(n).GetDouble()).ToArray();

        foreach (var n in verteilung.GetProperty("nur_mit_felstalent_oder_profil_big_wall").EnumerateArray()) _nurFels |= Bit(nachName[n.GetString()!].Nr);
    }

    private static string CodeAus(JsonElement kuerzel, EigenschaftArt art, string name) => art switch
    {
        EigenschaftArt.MachtNie => kuerzel.GetProperty("macht_nie").GetProperty(name["Nie ".Length..]).GetString()!,
        EigenschaftArt.Mag or EigenschaftArt.Gegend => kuerzel.GetProperty("mag").GetProperty(name["Mag ".Length..]).GetString()!,
        _ => kuerzel.GetProperty("eigenschaften").GetProperty(name.ToLowerInvariant()).GetProperty("kuerzel").GetString()!,
    };

    private static UInt128 Bit(int nr) => UInt128.One << nr;

    public Eigenschaft this[int nr] => _alle[nr];
    public Eigenschaft? Finde(string code) => _nachCode.GetValueOrDefault(code);

    /// <summary>Schließen sich die beiden aus (Gegensatz)?</summary>
    public bool Gegensatz(Eigenschaft a, Eigenschaft b) => (_schliesstAus[a.Nr] & Bit(b.Nr)) != 0;

    /// <summary>Braucht diese Eigenschaft den Schwerpunkt Fels und Big Wall?</summary>
    public bool NurMitFelstalent(Eigenschaft e) => (_nurFels & Bit(e.Nr)) != 0;

    /// <summary>Schwerpunkt nach der Region (P206).</summary>
    public Schwerpunkt WuerfleSchwerpunkt(Zufall r, string region) => (Schwerpunkt)r.Choices(SchwerpunktStellen, _talentJeRegion[region])[0];

    private static readonly int[] SchwerpunktStellen = { 0, 1, 2, 3, 4, 5, 6 };

    /// <summary>
    /// Körper, Charakter, Macht nie, Mag und Gegend der Reihe nach (P206), Gegenstück zu kletterer() in
    /// verfahren/spiel/eigenschaften_probe.py. Region, Talent und was schon da ist ändern die Gewichte.
    /// </summary>
    public List<byte> Wuerfle(Zufall r, string region, Schwerpunkt schwerpunkt, bool profilBigWall = false)
    {
        var hat = new List<byte>(16);
        for (int art = 0; art < Arten; art++) WuerfleArt(r, (EigenschaftArt)art, hat, region, schwerpunkt, profilBigWall);
        return hat;
    }

    /// <summary>Eine Art dazuwürfeln. Was schon in <paramref name="hat"/> steht, zählt für Gegensätze und Gewichte.</summary>
    public void WuerfleArt(Zufall r, EigenschaftArt art, List<byte> hat, string region, Schwerpunkt schwerpunkt, bool profilBigWall = false)
    {
        var region_ = _jeRegion[region];
        var talent = _jeTalent[(int)schwerpunkt];
        var liste = _wuerfelbar[(int)art];
        var grund = _grund[(int)art];
        var (zahlen, zahlGewichte) = _anzahl[(int)art];
        int n = r.Choices(zahlen, zahlGewichte)[0];

        UInt128 belegt = 0;
        foreach (byte h in hat) belegt |= Bit(h);
        var wahl = new List<byte>(liste.Length);
        var gewichte = new List<double>(liste.Length);
        for (int i = 0; i < n; i++)
        {
            wahl.Clear(); gewichte.Clear();
            double summe = 0;
            for (int j = 0; j < liste.Length; j++)
            {
                int k = liste[j].Nr;
                if ((belegt & Bit(k)) != 0 || (_schliesstAus[k] & belegt) != 0) continue;
                if ((_nurFels & Bit(k)) != 0 && schwerpunkt != Schwerpunkt.FelsBigWall && !profilBigWall) continue;
                double g = grund[j];
                g *= talent[k] * region_[k];
                foreach (byte h in hat) g *= _mal[k, h];
                wahl.Add((byte)k); gewichte.Add(g);
                summe += g;
            }
            if (summe > 0)
            {
                byte neu = r.Choices(wahl, gewichte)[0];
                hat.Add(neu);
                belegt |= Bit(neu);
            }
        }
    }
}
