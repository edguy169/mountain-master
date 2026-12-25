using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Tests.Karriere.Fern;

/// <summary>Blatt und Karte nebeneinander (P122, P116). Dafür müssen die Karten daneben liegen, sonst fallen diese Prüfungen aus.</summary>
public static class FernKarteTests
{
    private const string Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER";

    /// <summary>Die schnelle Vorausschau muss bei jeder Stelle dasselbe sagen wie die des Spielers, bei Zeit, Kraft und Sturz auf ein Promille. Steine und Lawinen nimmt sie für das ganze Höhenband von 300 m, das darf ein paar Prozent dieser kleinen Zahl ausmachen.</summary>
    [Pruefung]
    public static void Die_schnelle_Vorausschau_sagt_dasselbe_wie_die_genaue()
    {
        string alles = ""; foreach (string fall in new[] { "nose", "eiger", "westflanke", "wadirum" }) { var aus = new StringWriter(); Vergleich.Blicke(fall, 1, aus, 1e-3, .06); string s = aus.ToString(); Ist.Wahr(s.Contains("Stellen verglichen") && !s.Contains(" 0 Stellen"), "es wurde verglichen: " + s.Trim()); alles += s; } Ist.Wahr(!alles.Contains("verschieden"), alles.Trim());
    }

    /// <summary>Dieselben Leute, dieselbe Route, dasselbe Wetter, derselbe Würfel. Am Eiger sind es 300, denn bei 60 macht der Zufall allein schon 9 % aus. Der große Vergleich mit genug Läufen für die 5 % steht im Bericht (dotnet ... fern --paare).</summary>
    [Pruefung]
    public static void Auf_dem_Blatt_geht_eine_Tour_genauso_aus_wie_auf_der_Karte()
    {
        var alle = new List<Vergleich.Paar>(); foreach (var (karte, zahl) in new[] { (Ort.WadiRum, 80), (Ort.Eiger, 300), (Ort.Yosemite, 40) }) alle.AddRange(Vergleich.Paare(karte, zahl, 1975, 5000));
        int gleich = alle.Count(p => p.Nah.Oben == p.Fern.Oben && p.Nah.Tote == p.Fern.Tote); double nah = alle.Sum(p => p.Nah.Stunden), fern = alle.Sum(p => p.Fern.Stunden); int obenNah = alle.Count(p => p.Nah.Oben), obenFern = alle.Count(p => p.Fern.Oben);
        Console.WriteLine($"  {alle.Count} Touren: Gipfel {obenNah} nah, {obenFern} fern, {gleich} gehen gleich aus, Stunden {nah:0} nah, {fern:0} fern"); Ist.Wahr(gleich >= alle.Count * .9, $"{gleich} von {alle.Count} gehen gleich aus"); Ist.Wahr(Math.Abs(fern / nah - 1) < .05, "sie dauern gleich lang"); Ist.Wahr(Math.Abs(obenNah - obenFern) <= alle.Count * .05, "gleich viele kommen oben an");
    }

    private static (Karrierewelt K, Fernwelt.Ohr O) AmEiger(int leute, long saat)
    {
        string p = Ort.Karte(Ort.Eiger) ?? throw new PruefungFaelltAus("die Karte vom Eiger liegt nur in mountain-master-maps und ist hier nicht da"); var (k, o) = Fernwelt.Neu(leute, saat); foreach (var l in k.Bestand.Lebende) for (int f = 0; f < 10; f++) l.Kletterer.Koennen[f] = (byte)Math.Max(6, (int)l.Kletterer.Koennen[f]);
        Ist.Wahr(k.Kern.Betrete(p).Ok, "die Gegend ist da"); return (k, o);
    }

    [Pruefung]
    public static void Kommt_der_Spieler_dazu_klettern_ferne_Teams_auf_der_Karte_weiter()
    {
        var (k, o) = AmEiger(300, 4); k.BisZu(new DateOnly(1963, 7, 1)); const string wand = "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE"; var w = new Zufall("dazu"); int los = 0;
        IReadOnlyList<(Fahrt Fahrt, Bergtour Tour)> da = Array.Empty<(Fahrt, Bergtour)>(); int tote = 0;
        for (int t = 0; t < 30 && da.Count < 2; t++)
        {
            for (int i = 0; i < 3; i++) { var l = k.Bestand.Lebende.Where(p => k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0).Skip((int)w.RandRange(150)).Take(2).Select(p => p.Nummer).ToArray(); foreach (int n in l) for (int f = 0; f < 10; f++) k.Bestand[n].Kletterer.Koennen[f] = 9; k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Eiger, wand, l[0], l, k.Heute, 12)); los++; }
            k.Weiter(); k.Kern.BaueWelt(1963, k.Saat); tote = k.Bestand.Anzahl - k.Bestand.AnzahlLebende; da = da.Concat(k.Fern.AufDieKarte()).ToArray();
        }
        Ist.Wahr(da.Count > 0, $"von {los} Teams in der Nordwand ist jemand über Nacht oben");
        foreach (var (f, t) in da)
        {
            var jetzt = t.Gruppen.Where(g => g.Stand == Gruppenstand.Unterwegs).Select(g => g.Jetzt).ToArray(); Ist.Wahr(jetzt.Length > 0 && jetzt.All(j => DateOnly.FromDateTime(j) >= f.BergAb && DateOnly.FromDateTime(j) <= k.Heute.AddDays(1)), "ihre Uhr steht auf jetzt"); Ist.Wahr(t.Gruppen.SelectMany(g => g.Leute).All(l => ReferenceEquals(l.Wer, k.Bestand[l.Nummer].Kletterer) && f.Leute.Contains(l.Nummer)), "es sind die Leute aus der Welt");
            Ist.Wahr(t.Verlauf.Stuecke.All(s => s.Felder.All(x => x >= 0 && x < k.Kern.Gelaende!.N)), "die Felder sind die der Karte"); foreach (var s in t.Verlauf.Stuecke) for (int i = 1; i < s.Felder.Length; i++) Ist.Wahr(s.Felder[i] == s.Felder[i - 1] || k.Kern.Gelaende!.Nachbarn(s.Felder[i - 1]).Contains(s.Felder[i]), "und hängen dort zusammen");
        }
        k.Weiter(); foreach (var (f, t) in da) k.Fern.RechneZuEnde(f, t); k.Fern.VonDerKarte(); k.Weiter(40); Ist.Gleich(los, o.Alles.OfType<VomBergZurueck>().Count(), "alle kommen zurück, auch die von der Karte"); Console.WriteLine($"  {da.Count} von {los} Teams standen auf der Karte, davor {tote} Tote, danach {k.Bestand.Anzahl - k.Bestand.AnzahlLebende}");
    }

    [Pruefung]
    public static void Klettert_der_Spieler_eine_neue_Route_entsteht_ihr_Blatt_sofort_und_andere_koennen_sie_fern_gehen()
    {
        var (k, o) = AmEiger(200, 6); k.BisZu(new DateOnly(1963, 7, 1)); k.Kern.BaueWelt(1963, k.Saat); var g = k.Kern.Gelaende!; var blatt = Blattregal.Von(k.Kern).Hole(g.Ordner);
        // Neben einer Route hinauf, über Felder, die auf keinem Blatt stehen
        var alt = g.Routen.First(r => r.Ziel == Eiger && r.LeichtesterWeg && r.Felder.Length > 10); var weg = Umweg(g, alt.Felder[0], alt.Felder[^1], alt.Felder.Skip(1).Take(alt.Felder.Length - 2).ToHashSet()); Ist.Wahr(weg.Count(f => blatt.ImBlatt(f) < 0) > 5, "die Linie liegt neben dem, was das Blatt kennt");
        var ich = k.Bestand.Lebende[3].Nummer; k.Fern.NeueRoute("EIGENE_1", Eiger, "Meine Route", weg, new[] { ich }, k.Heute); var r = k.Fern.Routen(Eiger).Single(x => x.Id == "EIGENE_1"); Ist.Wahr(r.Bekannt && r.Name == "Meine Route" && r.Jahr == 1963 && r.Hoehenmeter > 100, "sie steht bei den Routen"); Ist.Wahr(o.Alles.OfType<RouteEroeffnet>().Single().Leute.Contains(ich), "die Welt erfährt es");
        var l = k.Bestand.Lebende.Where(p => k.Leute.KannKlettern(p.Nummer)).Skip(10).Take(3).Select(p => p.Nummer).ToArray(); foreach (int n in l) for (int f = 0; f < 10; f++) k.Bestand[n].Kletterer.Koennen[f] = 10; var stand = System.Text.Json.Nodes.JsonNode.Parse(Weltprobe.Stand(k))!.AsObject(); var h = Karrierewelt.Laden(k.Kern, stand, Fernwelt.Themen.Und(() => o = new Fernwelt.Ohr()));
        h.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Eiger, "EIGENE_1", l[0], l, h.Heute, 12)); h.Weiter(25); var m = o.Alles.OfType<VomBergZurueck>().Single(); Ist.Gleich("EIGENE_1", m.Ergebnis.Route, "nach dem Laden geht ein anderes Team dieselbe Route"); Ist.Wahr(o.Alles.OfType<FerneTourVorbei>().Single() is { Versuche: > 0, Hoechster: > 0 } x, "und zwar auf ihrem Blatt"); Ist.Wahr(!m.Ergebnis.NeueRoute, "neu ist sie da nicht mehr");
        Console.WriteLine($"  Neue Route mit {weg.Count} Feldern, {stand["themen"]!["fern"]!.ToJsonString().Length / 1024} KB im Spielstand");
    }
    private static List<int> Umweg(Kern.Welt.Gelaende g, int von, int nach, HashSet<int> meide)
    {
        var her = new Dictionary<int, int> { [von] = -1 }; var q = new PriorityQueue<int, double>(); var kosten = new Dictionary<int, double> { [von] = 0 }; q.Enqueue(von, 0);
        while (q.TryDequeue(out int f, out _)) { if (f == nach) break; foreach (int n in g.Nachbarn(f)) { if (meide.Contains(n)) continue; double c = kosten[f] + 1 + g.Fels[n] * 3 + g.Eis[n] * 3; if (!kosten.TryGetValue(n, out double alt) || c < alt) { kosten[n] = c; her[n] = f; q.Enqueue(n, c); } } }
        var l = new List<int>(); for (int f = nach; f >= 0; f = her[f]) l.Add(f); l.Reverse(); return l;
    }
}
