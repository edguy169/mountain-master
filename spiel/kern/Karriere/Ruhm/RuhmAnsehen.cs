using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Ansehen, Ruhm und Lebenswerk über die Jahre (P34, P86, P88, P212). Niemand wird im Januar durchgegangen, gerechnet wird, wenn jemand fragt
public sealed partial class Ruhmthema
{
    /// <summary>Bis zu welchem Jahr der Rückgang läuft. Nach dem Tod sinkt nichts mehr.</summary>
    private int JahrFuer(int wer) => (K.Bestand.Finde(wer)?.Todestag ?? K.Heute).Year;

    private double Heute(double wert, double werk, int seit, int bis) { for (int j = seit; j < bis; j++) wert = R.NachEinemJahr(wert, werk); return wert; }

    public double Ansehen(int wer) => _name.Finde(wer) is { } n ? Heute(n.Ansehen, n.Lebenswerk, n.Jahr, JahrFuer(wer)) : 0;
    public double Ruhm(int wer) => _name.Finde(wer) is { } n ? Heute(n.Ruhm, n.Ruhmeswerk, n.Jahr, JahrFuer(wer)) : 0;
    public double Lebenswerk(int wer) => _name.Finde(wer)?.Lebenswerk ?? 0;
    public Szenestufe InDerSzene(int wer) => R.InDerSzene(Ansehen(wer));
    public Bekanntheit Bekannt(int wer) => R.Bekannt(Ruhm(wer));

    public IReadOnlyList<Leistungseintrag> Leistungen(int wer) => _name.Finde(wer) is not { } n ? Array.Empty<Leistungseintrag>()
        : n.Taten.Where(t => t.Was != 0).OrderByDescending(t => t.Wert).ThenBy(t => t.Jahr).Select(t => { var (art, was) = Worum(_id[t.Was]); return new Leistungseintrag(t.Jahr, _id[t.Ziel], was, t.Wert, Rund(t.Ruhm), t.Fahrt, art); }).ToArray();
    private static (Leistungsart, string) Worum(string was)
    {
        int i = was.IndexOf('|'); if (i < 0) return (Leistungsart.Tour, was); string rest = was[(i + 1)..];
        return was[..i] switch { "berg" => (Leistungsart.Tour, ""), "team" => (Leistungsart.NurImTeam, rest.StartsWith("berg|", StringComparison.Ordinal) ? "" : rest), "versuch" => (Leistungsart.Versuch, ""), "liste" => (Leistungsart.Sammelziel, rest), "frueher" => (Leistungsart.Frueher, rest), "drama" => (Leistungsart.Drama, ""), "ehrung" => (Leistungsart.Ehrung, rest), _ => (Leistungsart.Tour, was) };
    }

    /// <summary>Rechnet den Rückgang bis heute fest ein, bevor sich etwas ändert.</summary>
    private Name Aktuell(int wer)
    {
        var n = _name[wer]; int jahr = JahrFuer(wer);
        if (n.Jahr < jahr) (n.Ansehen, n.Ruhm, n.Jahr) = (Rund(Ansehen(wer)), Rund(Ruhm(wer)), jahr);
        return n;
    }

    private void NeuesWerk(Name n) { n.Lebenswerk = Rund(R.Werk(n.Taten.Select(t => t.Wert).Concat(n.Alt.SelectMany(a => Enumerable.Repeat(a.Wert, a.Zahl))))); n.Ruhmeswerk = Rund(R.Werk(n.Taten.Select(t => t.Ruhm))); }

    /// <summary>Etwas Neues zählt: Der volle Wert kommt zum Ansehen dazu, höchstens bis zum Lebenswerk (P86). Bei einer Verbesserung nur, was über dem alten Wert liegt.</summary>
    /// <param name="ersetzt">Dieselbe Sache zählt nur einmal, mit dem höheren Wert.</param>
    private Tat Zaehle(int wer, string was, string ziel, double wert, double basis, double vermarktung, int fahrt, bool ersetzt)
    {
        var n = Aktuell(wer); int nr = _id[was]; wert = Rund(wert); basis = Rund(basis);
        var t = ersetzt ? n.Taten.FirstOrDefault(x => x.Was == nr) : null; double altWert = t?.Wert ?? 0, altRuhm = t?.Ruhm ?? 0;
        if (t is null) n.Taten.Add(t = new Tat { Was = nr, Ziel = _id[ziel], Jahr = K.Heute.Year, Vermarktung = vermarktung });
        if (wert > t.Wert) (t.Wert, t.Jahr, t.Fahrt) = (wert, K.Heute.Year, fahrt); else if (t.Fahrt == 0) t.Fahrt = fahrt;
        if (basis * vermarktung > t.Ruhm) (t.Basis, t.Vermarktung) = (basis, vermarktung);
        NeuesWerk(n); n.Ansehen = Rund(R.MitNeuem(n.Ansehen, t.Wert - altWert, n.Lebenswerk)); n.Ruhm = Rund(R.MitNeuem(n.Ruhm, t.Ruhm - altRuhm, n.Ruhmeswerk)); Kandidat(wer, n); PruefeBekanntheit(wer, n);
        return t;
    }

    /// <summary>Er macht mehr aus einer Tour, dann steigt der Ruhm um den Unterschied (P191).</summary>
    private void Vermarkte(int wer, Tat t, double dazu)
    {
        var n = Aktuell(wer); double alt = t.Ruhm; t.Vermarktung = Rund(t.Vermarktung + dazu); NeuesWerk(n); n.Ruhm = Rund(R.MitNeuem(n.Ruhm, t.Ruhm - alt, n.Ruhmeswerk)); PruefeBekanntheit(wer, n);
    }

    // ---- Womit jemand anfängt (P212) -------------------------------------------------------------------------------------------------------------

    private void NameKommt(Mensch p)
    {
        var n = new Name { Jahr = K.Heute.Year, Stand = p.Nummer == K.Spieler ? Karrierestand.Aktiv : K.Leute.StandAmAnfang(p.Nummer) }; _name[p.Nummer] = n; if (n.Stand == Karrierestand.Halbrente) _halbrente.Add(p.Nummer);
        if (R.Start.TryGetValue(p.Name, out var s) && s.GetProperty("geboren").GetInt32() == p.Kletterer.Geburtstag.Year && K.Heute.Year == Startregeln.ErstesJahr) { VonDamals(p, n, s); EhrungVonDamals(n, s); n.Stufe = (int)R.Bekannt(n.Ruhm); Kandidat(p.Nummer, n); return; }
        // Gewürfelte Leute: Jahr für Jahr nach denselben Regeln. Den Wert der üblichen Touren sagt ein fester Wurf, dann bleibt er beim Nachtragen gleich
        var jahre = new SortedDictionary<int, List<double>>(); int i = 0;
        foreach (var t in K.Leute.Vorgeschichte(p.Nummer)) { if (!jahre.TryGetValue(t.Jahr, out var l)) jahre[t.Jahr] = l = new(); l.Add(R.Ueblich(t.Stufe, Fest("ueblich", p.Nummer * 100 + i++))); }
        if (jahre.Count == 0) return;
        var alle = new List<double>(); double a = 0, werk = 0; int heute = K.Heute.Year;
        for (int j = jahre.Keys.First(); j <= heute; j++)
        {
            a = R.NachEinemJahr(a, werk);
            if (j < heute && jahre.TryGetValue(j, out var neu)) { alle.AddRange(neu); werk = R.Werk(alle); a = R.MitNeuem(a, neu.Sum(), werk); }
        }
        foreach (var g in alle.GroupBy(x => x).OrderByDescending(g => g.Key)) n.Alt.Add((g.Key, g.Count()));
        (n.Ansehen, n.Lebenswerk) = (Rund(a), Rund(werk)); Kandidat(p.Nummer, n);
    }

    private void VonDamals(Mensch p, Name n, JsonElement s)
    {
        foreach (var t in s.GetProperty("touren").EnumerateArray())
        {
            string tour = t.GetProperty("tour").GetString()!, art = t.GetProperty("art").GetString()!, rolle = t.GetProperty("rolle").GetString()!; int jahr = t.GetProperty("jahr").GetInt32(); double wert = t.GetProperty("ansehen").GetDouble();
            var e = R.Erfolge(p.Name, jahr) is { Count: > 0 } l ? l.FirstOrDefault(x => K.Regeln.Berge.Finde(x.Ziel) is { } b && tour.StartsWith(b.Name, StringComparison.Ordinal)) : null;
            string ziel = e?.Ziel ?? BergAus(tour), route = e?.Route is { Length: > 0 } r ? r : ziel.Length > 0 ? "frueher|" + tour : "";
            n.Taten.Add(new Tat { Was = _id[route.Length > 0 ? route : "frueher|" + tour], Ziel = _id[ziel], Jahr = jahr, Wert = wert, Basis = t.GetProperty("ruhm_basis").GetDouble(), Vermarktung = t.GetProperty("vermarktung").GetDouble() });
            // Was für die Sammelziele schon da ist: ohne den Rekord, den er damals hatte
            if (ziel.Length == 0 || art is "Höchster Punkt" or "Sammelziel" || rolle.Contains("nicht oben", StringComparison.Ordinal)) continue;
            double ohne = art switch { "Erstbesteigung" => R.Wert.Berg[0], "Neue Route" => R.Wert.Route[0], "Erste Wiederholung" => R.Wert.Berg[1], "Erste im Winter" => R.Wert.WinterMal[0], "Erste allein" => R.Wert.RangBerg[0], "Direttissima" => R.Wert.Route[0] * R.Wert.Direttissima, _ => 1 };
            // Beim Achttausender steckte noch der große Preis darin. Übrig bleibt höchstens, was eine gewöhnliche Tour dort bringt
            Sammle(n, ziel, e?.Route ?? "", Math.Min(wert / ohne, 500), art == "Erste im Winter" ? 2 : art == "Erste allein" ? 4 : 0, new DateOnly(jahr, 7, 1));
        }
        foreach (var g in s.GetProperty("uebliche_touren").EnumerateArray().GroupBy(u => u[1].GetDouble()).OrderByDescending(g => g.Key)) n.Alt.Add((g.Key, g.Count()));
        (n.Lebenswerk, n.Ansehen, n.Ruhmeswerk, n.Ruhm) = (s.GetProperty("lebenswerk").GetDouble(), s.GetProperty("ansehen").GetDouble(), s.GetProperty("ruhm_lebenswerk").GetDouble(), s.GetProperty("ruhm").GetDouble());
    }
    /// <summary>Der Berg steht in der Liste vor dem Komma.</summary>
    private string BergAus(string tour) { string name = tour.Split(',')[0].Trim(); return _bergNachName.TryGetValue(name, out var id) || _bergNachName.TryGetValue(name + " I", out id) ? id : ""; }
    private Dictionary<string, string>? _bergNamen; private Dictionary<string, string> _bergNachName => _bergNamen ??= K.Regeln.Berge.Alle.GroupBy(b => b.Name, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First().Id, StringComparer.Ordinal);
}
