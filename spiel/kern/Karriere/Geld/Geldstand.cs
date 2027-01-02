using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Geld;

/// <summary>Eine freie Zeit, die jemand angemeldet hat (P79, P218).</summary>
internal sealed class Freizeit
{
    public DateOnly Von, Plan;
    /// <summary>Bis dahin arbeitet er wirklich nicht. Bei Lehrern geht das bis nach den nächsten Sommerferien.</summary>
    public DateOnly Bis;
    /// <summary>Der erste Schultag, der ihm fehlt, nur bei Lehrern.</summary>
    public DateOnly? Erster;
    /// <summary>0, wenn sie zu keiner Fahrt gehört.</summary>
    public int Fahrt;
    /// <summary>Verlorener Lohn im Ganzen, und ob er schon vom Konto ging.</summary>
    public int Verlust;
    public bool Bezahlt;
    /// <summary>Er wurde gerettet oder hat jemandem geholfen, zu spät kommen ist dann kein Ärger (P79).</summary>
    public bool Entschuldigt;
    /// <summary>Um so viele Tage verschieben sich dadurch Studium oder Lehre.</summary>
    public int Verschoben;
    /// <summary>In dieser Zeit lag er krank, und der Lohn dafür ging noch nicht ab, weil er ohnehin frei hatte. Gibt er die Tage zurück, wird das nachgeholt (RED3-C, B2).</summary>
    public DateOnly? KrankAb, KrankBis;
    /// <summary>Bezahlte Urlaubstage je Jahr.</summary>
    public List<(int Jahr, int Tage)> Urlaub = new();

    public JsonArray Schreibe()
    {
        var a = new JsonArray(Von.DayNumber, Plan.DayNumber, Bis.DayNumber, Erster?.DayNumber ?? 0, Fahrt, Verlust, (Bezahlt ? 1 : 0) + (Entschuldigt ? 2 : 0) + (KrankAb is null ? 0 : 4), Verschoben);
        if (KrankAb is { } ab) { a.Add(ab.DayNumber); a.Add(KrankBis!.Value.DayNumber); }
        foreach (var (j, t) in Urlaub) { a.Add(j); a.Add(t); }
        return a;
    }

    public static Freizeit Lies(JsonNode n)
    {
        int Z(int i) => n[i]!.GetValue<int>();
        var x = new Freizeit { Von = DateOnly.FromDayNumber(Z(0)), Plan = DateOnly.FromDayNumber(Z(1)), Bis = DateOnly.FromDayNumber(Z(2)), Erster = Z(3) == 0 ? null : DateOnly.FromDayNumber(Z(3)), Fahrt = Z(4), Verlust = Z(5), Bezahlt = (Z(6) & 1) != 0, Entschuldigt = (Z(6) & 2) != 0, Verschoben = Z(7) };
        int erst = 8;
        if ((Z(6) & 4) != 0) { (x.KrankAb, x.KrankBis) = (DateOnly.FromDayNumber(Z(8)), DateOnly.FromDayNumber(Z(9))); erst = 10; }
        for (int i = erst; i < n.AsArray().Count; i += 2) x.Urlaub.Add((Z(i), Z(i + 1)));
        return x;
    }
}

/// <summary>Alles, was das Thema Geld über einen Menschen weiß. Im Spielstand steht nur, was vom Üblichen abweicht.</summary>
internal sealed partial class Geldstand
{
    // Konto
    /// <summary>Kontostand am Tag <see cref="Seit"/>. Bei anderen kommt seitdem jeden Monat <see cref="Summe"/> dazu (P145), beim Spieler steht hier jede Buchung sofort.</summary>
    public int Stand, Summe;
    public DateOnly Seit;
    public DateOnly? SchuldenSeit;
    public long LeerNr, StufeNr;

    // Beruf
    public string Beruf = Berufe.Arbeitslos;
    public DateOnly BerufSeit;
    /// <summary>Nur beim Spieler: Lohn vor einem Wechsel in diesem Monat, ab wann danach gezählt wird und bis wohin der Lohn bezahlt ist.</summary>
    public double LohnVor;
    public DateOnly? LohnAb, LohnBis;
    /// <summary>Bis dahin arbeitet er noch nicht wieder, etwa nach einem Umzug ins Ausland.</summary>
    public DateOnly? GesperrtBis;
    /// <summary>Diese Stelle bekommt er, sobald sie frei oder sein Abschluss anerkannt ist.</summary>
    public string Wartet = "";
    public DateOnly? AnerkanntAb;
    /// <summary>Er wäre am liebsten Bergführer, darf aber noch nicht.</summary>
    public bool WillFuehren;
    /// <summary>Wozu er gerade lernt oder studiert, und bis wann.</summary>
    public string Lernt = "";
    public DateOnly LerntBis;
    /// <summary>Bis dahin setzt er im Studium aus.</summary>
    public DateOnly? PauseBis;
    /// <summary>Arbeitstage im Monat neben dem Studium, 0, 5 oder 11.</summary>
    public int Nebenjob;
    public bool Abitur = true;
    /// <summary>Berufe mit Abschluss, die er gelernt hat.</summary>
    public SortedSet<string> Gelernt = new(StringComparer.Ordinal);
    public List<Freizeit> Frei = new();
    public SortedDictionary<int, int> UrlaubWeg = new();
    public List<(DateOnly Tag, int Tage)> Fehlt = new();
    public DateOnly? KrankBezahltBis;
    /// <summary>Nur beim Spieler: Tage, an denen er unbezahlt fehlt, etwa verletzt, mit dem Lohn dafür. Er geht Monat für Monat vom Lohn ab.</summary>
    public readonly SortedDictionary<int, double> FehlTage = new();
    /// <summary>Klettergeld seit dem letzten Geburtstag und in dem Jahr davor, dazu wie viele Jahre es hintereinander zum Leben gereicht hat (P271).</summary>
    public int KletterNeu, KletterJahr, ProfiJahre;
    /// <summary>Nur beim Spieler: schon geführte Tage in diesem Monat.</summary>
    public double Gefuehrt;

    public JsonObject Schreibe()
    {
        var o = new JsonObject { ["k"] = new JsonArray(Stand, Summe, Seit.DayNumber), ["b"] = Beruf, ["s"] = BerufSeit.DayNumber };
        void Tag(string n, DateOnly? t) { if (t is { } x) o[n] = x.DayNumber; }
        void Zahl(string n, long z) { if (z != 0) o[n] = z; }
        void Text(string n, string s) { if (s.Length > 0) o[n] = s; }
        Tag("schuld", SchuldenSeit); Zahl("leer", LeerNr); Zahl("stufe", StufeNr); Tag("gesperrt", GesperrtBis); Text("wartet", Wartet); Tag("anerkannt", AnerkanntAb);
        if (WillFuehren) o["will"] = 1;
        if (Lernt.Length > 0) o["lernt"] = new JsonArray(Lernt, LerntBis.DayNumber);
        Tag("pause", PauseBis); Zahl("neben", Nebenjob);
        if (!Abitur) o["ohneabi"] = 1;
        if (Gelernt.Count > 0) o["kann"] = new JsonArray(Gelernt.Select(x => (JsonNode?)x).ToArray());
        if (Frei.Count > 0) o["frei"] = new JsonArray(Frei.Select(x => (JsonNode?)x.Schreibe()).ToArray());
        if (UrlaubWeg.Count > 0) o["urlaub"] = new JsonArray(UrlaubWeg.SelectMany(x => new JsonNode?[] { x.Key, x.Value }).ToArray());
        if (Fehlt.Count > 0) o["fehlt"] = new JsonArray(Fehlt.SelectMany(x => new JsonNode?[] { x.Tag.DayNumber, x.Tage }).ToArray());
        Tag("krank", KrankBezahltBis);
        if (KletterNeu != 0 || KletterJahr != 0 || ProfiJahre != 0) o["kletter"] = new JsonArray(KletterNeu, KletterJahr, ProfiJahre);
        if (Gefuehrt != 0) o["gefuehrt"] = Gefuehrt;
        if (LohnVor != 0) o["lohnvor"] = LohnVor;
        if (FehlTage.Count > 0) o["fehltage_lohn"] = new JsonArray(FehlTage.SelectMany(x => new JsonNode?[] { x.Key, x.Value }).ToArray());
        Tag("lohnab", LohnAb); Tag("lohnbis", LohnBis);
        SchreibeHaushalt(o); SchreibeAusruestung(o); SchreibeRuf(o);
        return o;
    }

    public static Geldstand Lies(JsonNode n)
    {
        var o = n.AsObject();
        var k = o["k"]!;
        DateOnly? Tag(string x) => o[x] is { } t ? DateOnly.FromDayNumber(t.GetValue<int>()) : null;
        int Zahl(string x) => o[x]?.GetValue<int>() ?? 0;
        var g = new Geldstand
        {
            Stand = k[0]!.GetValue<int>(), Summe = k[1]!.GetValue<int>(), Seit = DateOnly.FromDayNumber(k[2]!.GetValue<int>()), Beruf = o["b"]!.GetValue<string>(), BerufSeit = Tag("s")!.Value,
            SchuldenSeit = Tag("schuld"), LeerNr = o["leer"]?.GetValue<long>() ?? 0, StufeNr = o["stufe"]?.GetValue<long>() ?? 0, GesperrtBis = Tag("gesperrt"), Wartet = o["wartet"]?.GetValue<string>() ?? "", AnerkanntAb = Tag("anerkannt"),
            WillFuehren = o.ContainsKey("will"), PauseBis = Tag("pause"), Nebenjob = Zahl("neben"), Abitur = !o.ContainsKey("ohneabi"), KrankBezahltBis = Tag("krank"), Gefuehrt = o["gefuehrt"]?.GetValue<double>() ?? 0,
        };
        (g.LohnVor, g.LohnAb, g.LohnBis) = (o["lohnvor"]?.GetValue<double>() ?? 0, Tag("lohnab"), Tag("lohnbis"));
        foreach (var x in (o["fehltage_lohn"]?.AsArray() ?? new JsonArray()).Chunk(2)) g.FehlTage[x[0]!.GetValue<int>()] = x[1]!.GetValue<double>();
        if (o["lernt"] is { } l) (g.Lernt, g.LerntBis) = (l[0]!.GetValue<string>(), DateOnly.FromDayNumber(l[1]!.GetValue<int>()));
        foreach (var x in o["kann"]?.AsArray() ?? new JsonArray()) g.Gelernt.Add(x!.GetValue<string>());
        foreach (var x in o["frei"]?.AsArray() ?? new JsonArray()) g.Frei.Add(Freizeit.Lies(x!));
        if (o["urlaub"] is JsonArray u) for (int i = 0; i < u.Count; i += 2) g.UrlaubWeg[u[i]!.GetValue<int>()] = u[i + 1]!.GetValue<int>();
        if (o["fehlt"] is JsonArray f) for (int i = 0; i < f.Count; i += 2) g.Fehlt.Add((DateOnly.FromDayNumber(f[i]!.GetValue<int>()), f[i + 1]!.GetValue<int>()));
        if (o["kletter"] is { } kl) (g.KletterNeu, g.KletterJahr, g.ProfiJahre) = (kl[0]!.GetValue<int>(), kl[1]!.GetValue<int>(), kl[2]!.GetValue<int>());
        g.LiesHaushalt(o); g.LiesAusruestung(o); g.LiesRuf(o);
        return g;
    }

    partial void SchreibeHaushalt(JsonObject o);
    partial void LiesHaushalt(JsonObject o);
    partial void SchreibeAusruestung(JsonObject o);
    partial void LiesAusruestung(JsonObject o);
}
