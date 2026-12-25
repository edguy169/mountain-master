using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Leute;

/// <summary>Wer am 1. Januar 1963 da ist (P152, P161, P204, P209, P212, P230, P274). Die Sollwerte kommen aus den Vorlagen in verfahren/spiel und aus dem Konzept.</summary>
public static class StartTests
{
    private const int ImKonzept = 843;
    private static readonly Lazy<Karrierewelt> Start = new(() => Weltprobe.Neu(ImKonzept, 5, Themenwahl.Nur("leute")));
    private static Karrierewelt K => Start.Value;
    private static bool Vorgefertigt(Mensch p) => K.Regeln.Figuren.ContainsKey(p.Name);

    [Pruefung]
    public static void Die_Welt_hat_die_Leute_aus_dem_Konzept()
    {
        var l = K.Bestand.Lebende;
        Ist.Gleich(ImKonzept, l.Count, "Leute");
        Ist.Gleich(139, l.Count(Vorgefertigt), "Vorgefertigte");
        Ist.Gleich(22, l.Count(p => K.Leute.Rolle(p.Nummer) == Leuterolle.Legende), "Legenden");
        Ist.Gleich(30, l.Count(p => K.Leute.Rolle(p.Nummer) == Leuterolle.Gast), "Gäste");
        Ist.Gleich(53, l.Count(p => K.Leute.Rolle(p.Nummer) == Leuterolle.Organisator), "Organisatoren");
        int gewuerfelt = l.Count(p => K.Leute.Rolle(p.Nummer) == Leuterolle.Kletterer && !Vorgefertigt(p));
        Ist.Gleich(620, gewuerfelt, "Gewürfelte");
        Ist.Gleich(l.Count, l.Select(p => p.Name).Distinct().Count(), "kein Name doppelt");
        double frauen = l.Count(p => !Vorgefertigt(p) && p.Kletterer.Frau && K.Leute.Rolle(p.Nummer) == Leuterolle.Kletterer) / 620.0;
        Ist.Wahr(frauen is > .02 and < .09, $"1963 sind etwa 5 % Frauen, hier {frauen:P1}");
        foreach (var p in l.Where(p => K.Leute.Rolle(p.Nummer) == Leuterolle.Kletterer))
            Ist.Wahr(K.Bestand.Alter(p.Nummer) is >= 18 and <= 62 || Vorgefertigt(p), $"{p.Name} ist {K.Bestand.Alter(p.Nummer)}");
    }

    [Pruefung]
    public static void Fast_jeder_hat_einen_Partner_und_niemand_ist_allein()
    {
        var l = K.Bestand.Lebende.Where(p => !Vorgefertigt(p) && K.Leute.Rolle(p.Nummer) == Leuterolle.Kletterer).ToArray();
        double mit = l.Count(p => K.Leute.PartnerAmAnfang(p.Nummer) != 0) / (double)l.Length;
        Console.WriteLine($"  Mit Partner {mit:P0}, Bekannte im Schnitt {l.Average(p => K.Beziehungen.Bekannte(p.Nummer).Count()):0.0}");
        Ist.Wahr(mit is > .82 and < .94, $"die Vorlage hat 88 %, hier {mit:P1}");
        foreach (var p in l)
        {
            int x = K.Leute.PartnerAmAnfang(p.Nummer);
            if (x != 0) { Ist.Gleich(p.Nummer, K.Leute.PartnerAmAnfang(x), "Partner gegenseitig"); Ist.Wahr(K.Beziehungen.Vertrauen(p.Nummer, x) >= 70, "dem Partner vertraut man"); }
            Ist.Wahr(K.Beziehungen.Bekannte(p.Nummer).Any(), p.Name + " kennt niemanden");
        }
        Ist.Wahr(K.Bestand.Lebende.Where(p => p.Kletterer.Land == "CHINESE").All(p => K.Beziehungen.Bekannte(p.Nummer).All(b => K.Bestand[b].Kletterer.Land == "CHINESE" || Vorgefertigt(K.Bestand[b]) && Vorgefertigt(p))), "aus China kennt niemand Leute von draußen");
    }

    [Pruefung]
    public static void Zwanzig_grosse_Fahrten_stehen_schon_fest_und_niemand_ist_doppelt_dabei()
    {
        var alle = K.Fahrten.Alle.Where(f => K.Leute.Startexpedition(f.Nr) is not null).ToArray();
        var da = alle.Select(f => K.Leute.Startexpedition(f.Nr)!.Nummer).ToHashSet(); int nr = 0;
        string fehlen = string.Join(", ", K.Regeln.Daten["expeditionen_zum_start"].GetProperty("expeditionen").EnumerateArray().Where(_ => !da.Contains(nr++)).Select(e => e.GetProperty("ziele")[0].GetString() + " aus " + e.GetProperty("team").GetString()));
        Ist.Gleich("", fehlen, "diese Fahrten fehlen");
        foreach (var f in alle)
        {
            var s = K.Leute.Startexpedition(f.Nr)!; var soll = K.Regeln.Daten["expeditionen_zum_start"].GetProperty("expeditionen")[s.Nummer];
            Ist.Wahr(f.Leute.Contains(f.Leiter), s.Team + ": der Leiter ist dabei");
            Ist.Gleich(f.Leute.Count, f.Leute.Distinct().Count(), "niemand steht zweimal auf der Liste");
            Ist.Wahr(f.Leute.Count >= Math.Min(3, soll.GetProperty("kletterer").GetInt32()), $"{s.Team} hat nur {f.Leute.Count} Leute");
            foreach (var x in soll.GetProperty("figuren").EnumerateArray()) Ist.Wahr(f.Leute.Any(w => K.Bestand[w].Name == x.GetString()), $"{x.GetString()} fehlt bei {s.Team}");
        }
        foreach (var g in alle.SelectMany(f => f.Leute.Select(w => (w, f))).GroupBy(x => x.w).Where(g => g.Count() > 1))
        {
            var t = g.Select(x => x.f).OrderBy(f => f.Abreise).ToArray();
            for (int i = 1; i < t.Length; i++) Ist.Wahr(t[i].Abreise > t[i - 1].Rueckkehr, K.Bestand[g.Key].Name + " ist an zwei Bergen gleichzeitig");
        }
        Console.WriteLine($"  {alle.Sum(f => f.Leute.Count)} Plätze, davon {alle.SelectMany(f => f.Leute).Count(w => Vorgefertigt(K.Bestand[w]))} für Vorgefertigte");
    }

    [Pruefung]
    public static void Was_vorher_war_passt_zum_Startansehen()
    {
        foreach (var p in K.Bestand.Lebende)
        {
            var v = K.Leute.Vorgeschichte(p.Nummer);
            Ist.Wahr(v.Count <= 30 && v.All(t => t.Jahr is < 1963 and > 1870 && t.Stufe is >= 1 and <= 7), p.Name);
            if (K.Leute.Rolle(p.Nummer) == Leuterolle.Gast) Ist.Gleich(0, v.Count, "ein Gast hat nichts vorzuweisen");
        }
        Ist.Wahr(K.Bestand.Lebende.Any(p => K.Leute.HatteSchlaganfall(p.Nummer)), "einer hatte 1961 einen Schlaganfall");
    }

    [Pruefung]
    public static void Leiter_nehmen_Frauen_mit_wie_in_der_Vorlage()
    {
        var l = K.Bestand.Lebende.Where(p => !Vorgefertigt(p) && K.Leute.Rolle(p.Nummer) == Leuterolle.Kletterer && !p.Kletterer.Frau && !Startregeln.Staatskader(p.Kletterer.Land, 1963)).Select(p => p.Nummer).ToArray();
        int frau = K.Bestand.Lebende.First(p => p.Kletterer.Frau).Nummer;
        double gross = l.Count(w => !K.Beziehungen.Kennt(w, frau) && K.Leute.NimmtFrauMit(w, frau, true) == Frauenantwort.Ja) / (double)l.Length, klein = l.Count(w => K.Leute.NimmtFrauMit(w, frau, false) == Frauenantwort.Ja) / (double)l.Length;
        Console.WriteLine($"  1963 nehmen {gross:P0} sie auf eine große Expedition mit, {klein:P0} auf eine kleine Tour");
        Ist.Wahr(gross is > .05 and < .16, $"die Vorlage hat 10 %, hier {gross:P1}");
        Ist.Wahr(klein is > .22 and < .40, $"die Vorlage hat 29 bis 32 %, hier {klein:P1}");
    }

    [Pruefung]
    public static void Gleicher_Wuerfel_gibt_dieselbe_Welt_und_ein_Spieler_zaehlt_mit()
    {
        Ist.Gleich(Weltprobe.Stand(Weltprobe.Neu(200, 7)), Weltprobe.Stand(Weltprobe.Neu(200, 7)), "zweimal gebaut");
        var k = Weltprobe.Neu(200, 7, Themenwahl.Nur("leute"), true);
        Ist.Gleich(200, k.Bestand.AnzahlLebende, "Leute mit Spieler");
        Ist.Wahr(k.Bestand.Lebt(k.Spieler) && k.Beziehungen.Bekannte(k.Spieler).Any(), "auch wer gleich erwachsen anfängt, kennt schon jemanden");
    }

    [Pruefung]
    public static void Jedes_Jahr_kommen_neue_Kletterer_und_aus_kleinen_Laendern_auch()
    {
        var k = Weltprobe.Neu(ImKonzept, 3, Themenwahl.Nur("leute")); int vor = k.Bestand.Alle.Count(), tote = 0;
        k.Verteiler.Hoere<Gestorben>("pruefung", _ => tote++);
        var am = k.Bestand.Alle.Select(p => p.Nummer).ToHashSet();
        Weltprobe.Laufe(k, new DateOnly(1973, 1, 1));
        var neu = k.Bestand.Alle.Where(p => !am.Contains(p.Nummer)).ToArray();
        double jeJahr = neu.Length / 10.0;
        Console.WriteLine($"  {jeJahr:0.0} Neue im Jahr, {tote} Tote in zehn Jahren, danach leben {k.Bestand.AnzahlLebende}. Länder: {string.Join(", ", neu.GroupBy(p => p.Kletterer.Land).OrderByDescending(g => g.Count()).Select(g => g.Key + " " + g.Count()))}");
        Ist.Wahr(jeJahr is > 34 and < 56, $"37 bis 47 Gewürfelte im Jahr, dazu Verwandte, Nachfolger und Vorgefertigte, hier {jeJahr:0.0}");
        Ist.Wahr(k.Regeln.Figuren.Where(f => f.Value.GetProperty("entry_year").GetInt32() is > 1963 and <= 1972).All(f => k.Bestand.Alle.Any(p => p.Name == f.Key)), "die späteren Vorgefertigten sind gekommen");
    }
}
