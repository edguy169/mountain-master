using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Umziehen (P205). Was es kostet, wie lange es vorher feststeht und wohin man nicht darf. Ob und wann jemand umziehen will, entscheidet er einmal im Jahr (P268), das gehört Thema 4.</summary>
public sealed partial class Leutethema
{
    private void VerbindeUmzug()
    {
        Auf<ReisetageAnders>(m => { if (K.SpielerLebt && m.Fahrt.Leute.Contains(K.Spieler) && !K.Zeit.WaehltGerade) K.Beziehungen.Notiere(m.Fahrt.Leiter == K.Spieler ? 0 : m.Fahrt.Leiter, TextRef.Von(m.Fahrt.Leiter == K.Spieler ? "karriere_leute.reise_anders" : "karriere_leute.reise_anders_leiter", ("wer", Wer(m.Fahrt.Leiter).Name), ("ziel", K.Regeln.Berge[m.Fahrt.Ziel].Name), ("ab", m.Fahrt.BergAb.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)), ("bis", m.Fahrt.Rueckkehr.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)))); });
        Faellig("leute/umzug", v =>
        {
            if (K.Fahrten.Laufende(v.Wer) is not null) { Merke(Monatsanfang(K.Heute.AddMonths(1)), "leute/umzug", v.Wer, 0, v.Angabe); return; }      // er ist gerade weg
            if (Darf(v.Wer, v.Angabe) is null) ZiehtUm(v.Wer, v.Angabe);
        });
    }

    public IReadOnlyList<string> Wohnorte => R.Orte.Alle;
    public string Wohnland(int wer) { var k = Wer(wer); return Land(k, k.Heimat); }
    /// <summary>Liegt der Ort im Land seiner Herkunft, gilt das. Manche Bergregion gehört zu mehreren Ländern.</summary>
    private string Land(Kletterer k, string ort) => R.Orte.In(ort, k.Land) ? k.Land : R.Orte.LaenderVon(ort).Order(StringComparer.Ordinal).FirstOrDefault() ?? k.Land;
    public DateOnly WohntDortSeit(int wer) => _person.Finde(wer) is { WohntSeit: > 0 and var t } ? DateOnly.FromDayNumber(t) : DateOnly.MinValue;

    private static DateOnly Monatsanfang(DateOnly t) => t.Day == 1 ? t : new DateOnly(t.Year, t.Month, 1).AddMonths(1);

    /// <summary>null, wenn er dorthin ziehen darf, sonst warum nicht.</summary>
    private string? Darf(int wer, string ort)
    {
        var k = Wer(wer); int jahr = K.Heute.Year; string von = Wohnland(wer), nach = Land(k, ort);
        if (!R.Orte.Gibt(ort)) return "karriere_leute.umzug_kein_ort";
        if (k.Heimat == ort) return "karriere_leute.umzug_wohnt_dort";
        if (Startregeln.Staatskader(von, jahr)) return "karriere_leute.umzug_kader";
        if (von == "CHINESE" || nach == "CHINESE") return "karriere_leute.umzug_china";
        int ab = K.Regeln.Daten["umziehen"].GetProperty("sowjetunion_und_osteuropa_ab").GetInt32();
        bool Ost(string land, string o) => R.IstOst(land) || R.OrtImOsten(o);
        if (jahr < ab && (Ost(von, k.Heimat) || Ost(nach, ort)) && (von != nach || Ost(von, k.Heimat) != Ost(nach, ort))) return "karriere_leute.umzug_grenze";
        return null;
    }

    /// <summary>Alles, was man von Europa aus mit der Bahn erreicht, ist ein Erdteil. Japan, Südkorea und Neuseeland liegen für sich.</summary>
    private static int Festland(string land) => land switch
    {
        "AMERICAN" or "CANADIAN" => 1, "ARGENTINIAN" or "CHILEAN" or "PERUVIAN" or "BOLIVIAN" or "ECUADORIAN" or "COLOMBIAN" => 2, "KENYAN" or "SOUTH_AFRICAN" => 3, "AUSTRALIAN" => 4, "NEW_ZEALANDER" => 5, "JAPANESE" => 6, "SOUTH_KOREAN" => 7, _ => 0,
    };

    private double Leben(string land)
    {
        var d = K.Regeln.Daten["lohn_und_leben"]; int i = 0, n = 0;
        foreach (var j in d.GetProperty("jahre").EnumerateArray()) { if (j.GetInt32() <= K.Heute.Year) i = n; n++; }
        return d.GetProperty("stufen").GetProperty(d.GetProperty("laender").GetProperty(K.Regeln.LandDeutsch(land))[i].GetString()!).GetProperty("leben").GetDouble();
    }

    public Umzugsauskunft Umzug(int wer, string heimat, string wohnung = "klein", int personen = 1, bool ersterAuszug = false)
    {
        if (Darf(wer, heimat) is { } nein) return new(false, nein, false, 0, 0, 0, K.Heute, 0, 0, false);
        static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
        var k = Wer(wer); var d = K.Regeln.Daten["umziehen"]; var w = d.GetProperty("wohnung").GetProperty(ersterAuszug ? "camping" : wohnung); var f = R.D.GetProperty("umziehen");
        string von = Wohnland(wer), nach = Land(k, heimat); bool ausland = von != nach, see = Festland(von) != Festland(nach);
        double km = R.Orte.Km(k.Heimat, heimat);
        double kosten = see ? Z(w, "hoechstens") : Math.Min(Z(w, "hoechstens"), (Z(w, "fest") + Z(w, "je_100_km") * km / 100) * Leben(von));
        double fahrt = see ? Z(f, "flug_fest") + Z(f, "flug_je_100_km") * Math.Min(km, 6000) / 100 + Z(f, "flug_ab_6000_je_100_km") * Math.Max(0, km - 6000) / 100 : Z(f, "bahn_je_100_km") * km / 100;
        if (K.Zeit.Fahrpreis(k.Heimat, heimat, K.Heute) is > 0 and var preis) fahrt = preis;      // Anfrage 30
        string wo = ausland ? "ausland" : "inland";
        bool abschluss = ausland && K.Geld.Beruf(wer) is "TEACHER" or "DOCTOR" or "LAWYER";
        return new(true, "", ausland, (int)Math.Round(kosten), (int)Math.Round(fahrt * personen), (int)Z(w, "packtage"), Monatsanfang(K.Heute.AddMonths(d.GetProperty("vorlauf_monate").GetProperty(wo).GetInt32())),
            km <= Z(d, "stelle_bleibt_bis_km") ? 0 : d.GetProperty("monate_ohne_lohn").GetProperty(wo).GetInt32(), ausland && abschluss ? d.GetProperty("anerkennung_monate_ausland").GetProperty("Lehrer").GetInt32() : 0, km <= Z(d, "stelle_bleibt_bis_km"));
    }

    public bool PlaneUmzug(int wer, string heimat)
    {
        var u = Umzug(wer, heimat);
        if (!u.Geht || !K.Bestand.Lebt(wer)) return false;
        Merke(u.FruehestensAm, "leute/umzug", wer, 0, heimat);
        Melde(new UmzugBeschlossen(wer, heimat, u.FruehestensAm));
        return true;
    }

    public void SageUmzugAb(int wer) => K.Vormerkliste.StreicheAlle("leute/umzug", wer);

    public bool ZiehtInsLand(int wer, string land)
    {
        var k = Wer(wer); if (!K.Bestand.Lebt(wer) || R.Orte.Alle.Where(o => R.Orte.In(o, land)).OrderBy(o => R.Orte.Km(k.Heimat, o)).ThenBy(o => o, StringComparer.Ordinal).FirstOrDefault() is not { } ort) return false;
        string vorher = k.Land; k.Land = land; K.Planung.NeuesLand(wer, vorher); ZiehtUm(wer, ort, true); return true;
    }
    public void ZiehtUm(int wer, string heimat) => ZiehtUm(wer, heimat, false);
    private void ZiehtUm(int wer, string heimat, bool nichtsDabei)
    {
        var k = Wer(wer); string von = k.Heimat;
        if (von == heimat || !K.Bestand.Lebt(wer)) return;
        if (!R.Orte.Gibt(heimat)) throw new ArgumentException("Diesen Ort gibt es nicht: " + heimat);
        if (_anOrt.TryGetValue(von, out var l)) Hinaus(l, wer);
        k.Heimat = heimat;
        InsVerzeichnis(k);
        _person[wer].WohntSeit = Tag;
        Melde(new Umgezogen(wer, von, heimat, nichtsDabei));
        K.Fahrten.NachUmzug(wer);
    }
}
