using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Kern.Wert;
// Nachstellen zum Bericht BERICHT_REDPROTO_K1. Aufruf: dotnet run -c Release -- <was>
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Seiten;
using Red5F;

Console.OutputEncoding = System.Text.Encoding.UTF8;
switch (args.Length > 0 ? args[0] : "")
{
    case "wochenplan": Wochenplan(); break;
    case "kalifornien": Kalifornien(); break;
    case "pauschal": Pauschal(); break;
    case "startwerte": Startwerte(); break;
    case "seile": Seile(); break;
    case "allein": Allein(); break;
    case "erste": Erste(); break;
    case "merkmale": Merkmale(); break;
    case "koerper": KoerperLauf(); break;
    case "wuerfeln": Wuerfeln(); break;
    case "freiallein": FreiAllein(); break;
    case "ruhe": Ruhetage(args.Length > 1 ? int.Parse(args[1]) : 5); break;
    case "still": Verschwiegen(args.Length > 1 ? int.Parse(args[1]) : 5); break;
    case "traeger": Traegerzeile(); break;
    case "meinung": ZweiteMeinung(); break;
    case "grat": Gratbreite(); Gratflaeche(); break;
    case "seillegen": { var br = new Bewegungsregeln(MountainMaster.Tests.Welt.JahrTests.Daten["bewegung"], MountainMaster.Tests.Welt.JahrTests.Daten["entscheiden_am_berg"]); var se = new Seilschaften(br); foreach (int l in new[] { 2, 3, 4 }) Console.WriteLine($"{l} Leute, 500 m, Kraft 6, 6500 m: {se.LastBeimSeillegen(l, 500, 6, 6500, 4)}"); break; }
    case "schneewissen": Schneewissen(); break;
    case "funk": OhneFunk(args.Length > 1 ? int.Parse(args[1]) : 1); break;
}

// Zweimal dieselbe Kindheit bis zum Wochenplan. Einmal alles auf Fels, einmal alles auf Eis, dann weiter bis 14.
static void Wochenplan()
{
    foreach (string art in new[] { "fels", "eis", "kraft" })
    {
        using var l = new KindheitLauf(1, true);
        l.Spiele("Bayern", touren: false, bis: "wochenplan");
        var k = l.Kern.Kindheit;
        Console.WriteLine($"{art}: Alter {k.Alter}, vorher Fels {k.Koennen(Faehigkeit.Fels):F2} Eis {k.Koennen(Faehigkeit.Eis):F2} Kraft {k.Koennen(Faehigkeit.Kraft):F2}");
        for (int i = 0; i < 31; i++) l.Klick("zeile_aendern", ("zeile", art), ("richtung", 1));
        Console.WriteLine($"  Plan Fels/Eis/Ausdauer/Kraft: {string.Join("/", k.Training)}");
        l.Klick("antwort", ("nr", 0));
        Console.WriteLine($"  nach dem Knopf: Alter {k.Alter}, Fels {k.Koennen(Faehigkeit.Fels):F2} Eis {k.Koennen(Faehigkeit.Eis):F2} Kraft {k.Koennen(Faehigkeit.Kraft):F2}, Plan {string.Join("/", k.Training)}");
    }
}

// Kalifornien mit 13: welche Knöpfe die Lehrtour wirklich anbietet.
static void Kalifornien()
{
    using var l = new KindheitLauf(1, true);
    l.Spiele("Kalifornien", bis: "eis");
    Console.WriteLine("Seite davor: " + string.Join(" | ", l.Werte["text"]!.AsArray().Select(x => x!.GetValue<string>())));
    var k = l.Kern.Kindheit;
    l.Klick("antwort", ("nr", 0));
    var t = k.Lehrtour;
    Console.WriteLine(t is null ? "keine Lehrtour" : "Lektionen: " + string.Join(", ", t.Plan.Lektionen.Select(x => x.Id)));
}

// Ab 15: immer "An jedem freien Tag", "Das Schwerste", "Allein", ohne eine Tour zu spielen.
static void Pauschal()
{
    int tot = 0, n = 0;
    for (int saat = 1; saat <= 12; saat++)
    {
        using var l = new KindheitLauf(saat, true);
        l.Spiele("Bayern", touren: false, bis: "wie_oft_15");
        var k = l.Kern.Kindheit; if (k?.Jetzt is null) continue; n++;
        var gelesen = new List<string>();
        for (int i = 0; i < 40 && k.Stand == Kindheitsstand.Laeuft && k.Jetzt is not null; i++)
        {
            string id = k.Jetzt.Kennung;
            int wahl = id.StartsWith("wie_oft") || id.StartsWith("wie_schwer") ? 2 : id.StartsWith("mit_wem") ? 1 : id.StartsWith("beruf") ? 0 : 1;
            var texte = l.Werte["text"]!.AsArray().Select(x => x!.GetValue<string>()).ToList();
            if (id.StartsWith("wie_") || id.StartsWith("mit_")) gelesen.AddRange(texte);
            l.Klick("antwort", ("nr", l.Werte["tour"]!.GetValue<bool>() ? 1 : wahl));
        }
        if (k.Stand == Kindheitsstand.Gestorben)
        {
            tot++;
            if (tot == 1) { Console.WriteLine("Gefragt wurde: " + string.Join(" | ", gelesen.Distinct())); Console.WriteLine("Todesseite: " + l.Werte["art"] + " | " + string.Join(" | ", l.Werte["text"]!.AsArray().Select(x => x!.GetValue<string>()))); }
        }
    }
    Console.WriteLine($"{tot} von {n} Kindern starben vor 18");
}

// Startwerte mit 18 je Talent und Aufwand, wie die Tabelle im Konzept. Feste Touren uebersprungen, Mitte aus den Ueberlebenden.
static void Startwerte()
{
    foreach (var talent in Enum.GetValues<Talentstufe>())
    {
        var zeile = new List<string>();
        for (int aufwand = 0; aufwand < 3; aufwand++)
        {
            var fels = new List<int>(); var summe = new List<int>();
            for (int saat = 1; saat <= 20; saat++)
            {
                using var l = new KindheitLauf(saat, true);
                l.Spiele("Bayern", touren: false, bis: "schule");
                var k = l.Kern.Kindheit; l.Kern.Kartei[k.Spieler].Talent = talent;
                for (int i = 0; i < 40 && k.Stand == Kindheitsstand.Laeuft; i++)
                {
                    var s = k.Jetzt; string id = s.Kennung;
                    k.Antworte(s.Antworten.Count < 2 ? 0 : id == "wochenplan" || id.StartsWith("wie_oft") ? aufwand : id.StartsWith("wie_schwer") ? 1 : s.Vorschlag);
                }
                if (k.Stand != Kindheitsstand.Fertig) continue;
                var ich = l.Kern.Kartei[k.Spieler]; var werte = Enum.GetValues<Faehigkeit>().Select(f => (int)ich[f]).ToArray();
                fels.Add(ich[Faehigkeit.Fels]); summe.Add(werte.Sum());
            }
            fels.Sort(); summe.Sort();
            zeile.Add(fels.Count == 0 ? "alle tot" : $"Fels {fels[fels.Count / 2]}, {summe[summe.Count / 2]} Punkte ({fels.Count})");
        }
        Console.WriteLine($"{talent}: " + string.Join(" | ", zeile));
    }
}

// K103: Fixseile, an denen niemand ist. Die Seile einer Expedition legen, dann 30 Tage rechnen, was auf sie herunterkommt.
static void Seile()
{
    const string Guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE";
    int gelegt = 0, abgerissen = 0;
    for (int saat = 1; saat <= 6; saat++)
    {
        using var k = new MountainMaster.Kern.Spielkern(MountainMaster.Tests.Ort.Wurzel(), saat); k.Starte(); k.Betrete(MountainMaster.Tests.Ort.Eiger); k.BaueWelt(1966, saat);
        var tag = new DateOnly(1966, 7, 1); var l = new List<Mitglied>();
        foreach (var kl in k.Zufallsteam(Guggi, 12, 1966, Vorlagenstufe.SehrGut))
        {
            k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300);
            var m = k.Mitglied(kl.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel), 6);
            l.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = Zielgewicht.Gross, Vertraut = m.Vertraut, Mag = m.Mag });
            l[^1].Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3);
        }
        var ht = new HashSet<int>(); var v = k.PlaneExpedition(l[0].Nummer, l, ht, MountainMaster.Kern.Linien.Linie.Aus(k.Gelaende!.Route(Guggi)!), tag);
        var x = k.BeginneExpedition(v, l, ht, l[0].Nummer, tag, 40, 2);
        var ka = (Expeditionskarte)x.Berg;
        for (int i = 1; i <= x.Letztes; i++) ka.Vorbereitet(i, tag);
        var u = k.Unterwegs; int vorher = u.Fixseile.Anzahl, weg = 0;
        for (int d = 0; d < 30; d++) weg += u.AmBerg(tag.AddDays(d), 0, 24).Sum(e => e.Seile);
        gelegt += vorher; abgerissen += weg;
        Console.WriteLine($"Saat {saat}: {vorher} Seilstücke gelegt, in 30 Tagen hätten Lawine, Stein und Eis {weg} abgerissen");
    }
    Console.WriteLine($"zusammen {abgerissen} von {gelegt}; AmBerg hat im Spiel keinen Aufrufer");
}

// K119: Schickt der Spieler als Leiter jemand anderen allein los, darf das nur gesund, bei Tag und guter Sicht auf bekanntem Weg ohne Spalten (oder mit Fixseilen).
static void Allein()
{
    const string Guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE";
    for (int saat = 1; saat <= 4; saat++)
    {
        using var k = new MountainMaster.Kern.Spielkern(MountainMaster.Tests.Ort.Wurzel(), saat); k.Starte(); k.Betrete(MountainMaster.Tests.Ort.Eiger); k.BaueWelt(1966, saat);
        var tag = new DateOnly(1966, 7, 1); var l = new List<Mitglied>(); int i = -1;
        foreach (var kl in k.Zufallsteam(Guggi, 6, 1966, Vorlagenstufe.SehrGut))
        {
            i++; k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300);
            var m = k.Mitglied(kl.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel), 6);
            l.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = Zielgewicht.Gross, Spieler = i == 0, Vertraut = m.Vertraut, Mag = m.Mag });
            l[^1].Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3);
        }
        var ht = new HashSet<int>(); var v = k.PlaneExpedition(l[0].Nummer, l, ht, MountainMaster.Kern.Linien.Linie.Aus(k.Gelaende!.Route(Guggi)!), tag);
        var x = k.BeginneExpedition(v, l, ht, l[0].Nummer, tag, 40, 2);
        int wer = l[1].Nummer;
        for (int d = 0; d < 12 && x.Stand == Expeditionsstand.Laeuft; d++)
        {
            var t = x.Von(wer); int von = t.Wo; if (von > 0) break;
            var ka = (Expeditionskarte)x.Berg;
            bool spalten = ka.Hinauf.Stellen.Take(ka.Lager[1]).Any(st => st.Glieder.Any(g => k.Gelaende!.Spalten[g.Feld] != 0));
            var plan = x.Vorschlag().ToDictionary(a => a.Wer);
            plan[wer] = new Tagesauftrag(wer, Tagwerk.ZumLager, 0, 1, 900);
            var wetter = x.Berg.Wetter(x.Heute); var datum = x.Heute;
            k.RechneTag(plan.Values.ToArray());
            var mit = plan.Values.Where(a => a.Wer != wer && a.Nach != a.Von).Count();
            Console.WriteLine($"Saat {saat} {datum:dd.MM.}: Wetter {wetter}, Spalten auf dem Weg {spalten}, allein nach Lager 1 geschickt, danach in Lager {x.Von(wer).Wo}, andere unterwegs {mit}");
            if (x.Von(wer).Wo > 0) break;
        }
        // zweiter Teil: was der Leiter des Spiels selbst plant
        int einzeln = 0, tage = 0; var bsp = "";
        while (x.Stand == Expeditionsstand.Laeuft && tage++ < 30)
        {
            var ka = (Expeditionskarte)x.Berg; var vs = x.Vorschlag().Where(a => a.Nach != a.Von).ToArray();
            foreach (var a in vs)
            {
                if (vs.Any(o => o.Wer != a.Wer && Math.Min(o.Von, o.Nach) <= Math.Min(a.Von, a.Nach) && Math.Max(o.Von, o.Nach) >= Math.Max(a.Von, a.Nach))) continue;
                int u = Math.Min(a.Von, a.Nach), o2 = Math.Max(a.Von, a.Nach); if (u >= ka.Lager.Length - 1 || o2 >= ka.Lager.Length) continue;
                var st = ka.Hinauf.Stellen.Skip(ka.Lager[u]).Take(ka.Lager[o2] - ka.Lager[u]).ToArray();
                if (st.Any(q => q.Glieder.Any(g => k.Gelaende!.Spalten[g.Feld] != 0) && !k.Unterwegs.Fixseile.Liegt(q))) { einzeln++; if (bsp == "") bsp = $"{x.Heute:dd.MM.} von Lager {a.Von} nach {a.Nach} ({a.Was})"; }
            }
            k.RechneTag();
        }
        Console.WriteLine($"Saat {saat}: Plan des Spiels, {einzeln} Mal jemand allein über Spalten ohne Fixseil, erstes Mal {bsp}");
    }
}

// K497: Ein anderes Team steht zuerst auf einem unbegangenen Weg. Merkt sich das Rekordbuch das?
static void Erste()
{
    string Route;
    int oben = 0, gemerkt = 0;
    using (var k0 = new MountainMaster.Kern.Spielkern(MountainMaster.Tests.Ort.Wurzel(), 1))
    {
        k0.Starte(); k0.Betrete(MountainMaster.Tests.Ort.Eiger); k0.BaueWelt(1963, 1);
        var frei = k0.Gelaende!.Routen.Where(r => r.Felder.Length > 5 && k0.Tourwertung.Buch.AnRoute(r.Id).Begangen == 0 && k0.Tourwertung.Buch.AnRoute(r.Id).Frei == 0).OrderBy(r => Math.Max(r.WertFels, r.WertEis)).ThenBy(r => r.Felder.Length).ToArray();
        Console.WriteLine($"1963 unbegangen: {frei.Length}; " + string.Join(", ", frei.Take(6).Select(r => $"{r.Id} ({Math.Max(r.WertFels, r.WertEis)}, {r.Felder.Length})")));
        if (frei.Length == 0) return; Route = "ROUTE_MOENCH_MOENCHEXPRESS";
    }
    for (int saat = 1; saat <= 30 && oben < 3; saat++)
    {
        using var k = new MountainMaster.Kern.Spielkern(MountainMaster.Tests.Ort.Wurzel(), saat); k.Starte(); k.Betrete(MountainMaster.Tests.Ort.Eiger); k.BaueWelt(1963, saat);
        var buch = k.Tourwertung.Buch; int vorher = buch.AnRoute(Route).Begangen;
        var tag = new DateOnly(1963, 8, 1); while (!Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt.Zone, 3900, tag))) tag = tag.AddDays(1);
        var nr = Enumerable.Range(0, 2).Select(_ => k.NeuerKletterer(new Vorlage(Schwerpunkt.FelsBigWall, Vorlagenstufe.Elite), 1963).Fertig(k.Kartei, k.Wuerfel).Nummer).ToArray();
        var g = k.Gelaende!; var r = g.Route(Route)!; var t = k.NeueTour(new Tourverlauf { Gegend = g.Ordner, Beginn = tag, BeginnUhr = 3.2, Ausgangspunkt = r.Felder[0], Ziellinie = Route }); t.Spielweise = Spielweise.Ueberspringen;
        var gr = new Berggruppe { Auf = Weg.Auf(g, r, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht), Ab = Weg.Auf(g, r, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht), Beginn = tag.ToDateTime(TimeOnly.MinValue).AddHours(3.2) };
        foreach (int z in Enumerable.Range(0, 2).Select(_ => k.NeuerKletterer(new Vorlage(Schwerpunkt.FelsBigWall, Vorlagenstufe.Elite), 1963).Fertig(k.Kartei, k.Wuerfel).Nummer).ToArray()) { var m = k.Mitglied(z, Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 7.5); gr.Leute.Add(new Mitglied(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Spieler = gr.Leute.Count == 0, Ziel = Zielgewicht.Gross, Rationen = 4 }); }
        t.Beginne(gr);
        var x = k.BeginneMitAnderen(tag, false); var a = k.LegeTeamAn(nr, Route, tag, beginn: tag.ToDateTime(TimeOnly.MinValue).AddHours(3));
        var ende = tag.AddDays(3).ToDateTime(TimeOnly.MinValue); int h = 200000; while (h-- > 0 && k.SchrittAmBerg(ende)) { }
        var v = a.Tour?.Verlauf; if (v is null) continue; int ziel = r.Felder[^1];
        double? Oben(Tourverlauf q) { var s = q.Stuecke.FirstOrDefault(s => s.Felder.Contains(ziel)); return s is null ? null : s.Tag.DayNumber * 24 + s.Uhr; }
        var erstW = k.TourwertungFuer(_ => false).Rechne(v); var meinW = k.TourwertungFuer(_ => false).Rechne(t.Verlauf);
        var erst = erstW.Leute.SelectMany(z => z.Leistungen).FirstOrDefault(); var mein = meinW.Leute.SelectMany(z => z.Leistungen).FirstOrDefault();
        if (mein is not null && saat <= 6) { var w2 = k.TourwertungFuer(_ => false).Rechne(t.Verlauf).Leute.SelectMany(z => z.Leistungen).First(); Console.WriteLine($"Saat {saat}: Spieler oben, Stufe {mein.Stufe}, Wert {mein.Wert(k.Wertregeln):0}; Rekordbuch danach {k.Tourwertung.Buch.AnRoute(Route).Begangen} Begehungen, dieselbe Tour noch einmal gewertet Wert {w2.Wert(k.Wertregeln):0}"); }
        if (erst is null || mein is null) { if (saat <= 6) Console.WriteLine($"Saat {saat}: nicht beide oben (anderes Team {erst is not null}, Spieler {mein is not null}; Stücke {v.Stuecke.Count}/{t.Verlauf.Stuecke.Count}, Stand {string.Join(",", a.Tour!.Gruppen.Select(q => q.Stand))}/{string.Join(",", t.Gruppen.Select(q => q.Stand))})"); continue; }
        oben++; int nachher = k.Tourwertung.Buch.AnRoute(Route).Begangen; if (nachher > vorher) gemerkt++;
        string Art(Leistung l) => $"Stufe {l.Stufe}, neue Route {l.Gipfel[0].NeueRoute}, Wert {l.Wert(k.Wertregeln):0}";
        Console.WriteLine($"Saat {saat}: anderes Team oben um {Oben(v) % 24:0.0} Uhr ({Art(erst)}), Spieler um {Oben(t.Verlauf) % 24:0.0} Uhr ({Art(mein)}); Rekordbuch vorher {vorher}, nachher {nachher}");
    }
    Console.WriteLine($"{oben} Mal oben, {gemerkt} Mal im Rekordbuch vermerkt");
}

// K009 bis K018: wirkt jede Körpereigenschaft in der Rechnung mit dem Wert aus dem Konzept?
static void Merkmale()
{
    var k = new MountainMaster.Kern.Spielkern(MountainMaster.Tests.Ort.Wurzel(), 5); k.Starte();
    var r = new MountainMaster.Kern.Zufall(5);
    var kl = MountainMaster.Kern.NeuerKletterer.Gewuerfelt(k.Anlage, k.Kartei, r, 1980).Fertig(k.Kartei, r);
    var m = k.Koerperregeln.GetType().GetMethod("MerkmaleVon", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
    var bleibt = kl.Eigenschaften.ToList();
    foreach (var code in new[] { "", "COLD_RESISTANT", "COLD_SENSITIVE", "HEAT_TOLERANT", "HEAT_SENSITIVE", "DEEP_RESERVES", "SHALLOW_RESERVES", "FAST_RECOVERY", "SLOW_RECOVERY", "INJURY_RESISTANT", "FRAGILE", "STRONG_STOMACH", "WEAK_STOMACH", "ALTITUDE_APPETITE", "LOW_APPETITE_AT_ALTITUDE", "LIGHT_SLEEPER", "HEAVY_SLEEPER" })
    {
        kl.Eigenschaften.Clear(); if (code.Length > 0) kl.Eigenschaften.Add(k.Anlage.Eigenschaften.Finde(code)!.Nr);
        Console.WriteLine($"{(code.Length == 0 ? "ohne" : code),-26} {m.Invoke(k.Koerperregeln, new object[] { kl })}");
    }
}
// K020 bis K038: würfelt das Spiel so, wie die Tabellen es sagen?
static void Wuerfeln()
{
    var k = new MountainMaster.Kern.Spielkern(MountainMaster.Tests.Ort.Wurzel(), 5); k.Starte();
    var e = k.Anlage.Eigenschaften; var r = new MountainMaster.Kern.Zufall(11); const int N = 40000;
    var talente = Enum.GetValues<MountainMaster.Kern.Schwerpunkt>();
    foreach (var region in e.Regionen)
    {
        var z = new int[talente.Length]; for (int i = 0; i < N; i++) z[(int)e.WuerfleSchwerpunkt(r, region)]++;
        Console.WriteLine($"Talent {region,-24} {string.Join(" ", z.Select(x => $"{100.0 * x / N:0}"))}");
    }
    var anz = new Dictionary<MountainMaster.Kern.EigenschaftArt, Dictionary<int, int>>(); var verbot = 0;
    var neu = 0; var jeTalent = new Dictionary<(int, string), int>(); var talentZahl = new int[talente.Length];
    string[] mag = { "NEW_ROUTES", "BIG_WALL", "WINTER", "ALTITUDE", "SIEGE", "SPEED" };
    for (int i = 0; i < N * 3; i++)
    {
        var t = e.WuerfleSchwerpunkt(r, "Westeuropa"); talentZahl[(int)t]++;
        var hat = e.Wuerfle(r, "Westeuropa", t).Select(n => e[n]).ToList();
        foreach (var art in Enum.GetValues<MountainMaster.Kern.EigenschaftArt>())
        {
            if (!anz.TryGetValue(art, out var d)) anz[art] = d = new(); int n = hat.Count(x => x.Art == art); d[n] = d.GetValueOrDefault(n) + 1;
        }
        for (int a = 0; a < hat.Count; a++) for (int b = a + 1; b < hat.Count; b++) if (e.Gegensatz(hat[a], hat[b])) verbot++;
        foreach (var x in hat) if (x.Art == MountainMaster.Kern.EigenschaftArt.Mag) { jeTalent[((int)t, x.Code)] = jeTalent.GetValueOrDefault(((int)t, x.Code)) + 1; if (x.Code.Contains("NEW_ROUTE")) neu++; }
    }
    foreach (var (art, d) in anz) Console.WriteLine($"Anzahl {art,-10} {string.Join("  ", d.OrderBy(x => x.Key).Select(x => $"{x.Key}: {100.0 * x.Value / (N * 3):0} %"))}");
    Console.WriteLine($"Verbotene Paare gewürfelt: {verbot}");
    Console.WriteLine($"Mag neue Routen (Westeuropa): {100.0 * neu / (N * 3):0} %");
    foreach (var code in jeTalent.Keys.Select(x => x.Item2).Distinct().OrderBy(x => x))
        Console.WriteLine($"Vorliebe {code,-22} {string.Join(" ", talente.Select(t => $"{100.0 * jeTalent.GetValueOrDefault(((int)t, code)) / Math.Max(1, talentZahl[(int)t]):0}"))}");
    Console.WriteLine("Talentreihe: " + string.Join(" ", talente));
    // K028 bis K030: Sherpas
    foreach (var land in k.Anlage.Laender.Where(l => l.Contains("NEPAL", StringComparison.OrdinalIgnoreCase) || l.Contains("IND", StringComparison.OrdinalIgnoreCase) && !l.Contains("INDO")))
    {
        var orte = new Dictionary<string, (int Alle, int Sherpa)>(); int sh = 0; const int M = 20000;
        var talentS = new SortedDictionary<int, int>(); var talentA = new SortedDictionary<int, int>(); double punkteS = 0, punkteA = 0; int nS = 0, nA = 0;
        for (int i = 0; i < M; i++)
        {
            var (ort, ist) = k.Anlage.WuerfleHeimat(r, land); var n = new MountainMaster.Kern.NeuerKletterer(k.Anlage, k.Kartei, 1980); n.SetzeHeimat(land, ort);
            n.SherpaGewaehlt = ist ?? (k.Anlage.Namen.Anteile(land, ort, 1980 - n.Alter + 18) is var an && an.TryGetValue(MountainMaster.Kern.Namen.Sherpa, out var s) && r.Random() * an.Values.Sum() < s);
            n.WuerfleTalent(r);
            var o = orte.GetValueOrDefault(n.Heimat); orte[n.Heimat] = (o.Alle + 1, o.Sherpa + (n.Sherpa ? 1 : 0)); if (n.Sherpa) { sh++; nS++; punkteS += n.Punkte; talentS[(int)n.Talent] = talentS.GetValueOrDefault((int)n.Talent) + 1; } else { nA++; punkteA += n.Punkte; talentA[(int)n.Talent] = talentA.GetValueOrDefault((int)n.Talent) + 1; }
        }
        Console.WriteLine($"{land}: gewürfelt {orte.Values.Sum(x => x.Alle)}, Sherpa {sh}; Orte " + string.Join(", ", orte.OrderByDescending(x => x.Value.Alle).Take(5).Select(x => $"{x.Key} {x.Value.Alle}/{x.Value.Sherpa}")));
        Console.WriteLine($"{land}: Talentstufen Sherpa {string.Join(" ", talentS.Select(x => x.Key + ":" + x.Value))} | andere {string.Join(" ", talentA.Select(x => x.Key + ":" + x.Value))}; Punkte im Schnitt Sherpa {(nS > 0 ? punkteS / nS : 0):0.0}, andere {(nA > 0 ? punkteA / nA : 0):0.0}");
    }
}

// K041 bis K070: Verletzungen, Heilen, Krankheiten, Durst, Heimat
static void KoerperLauf()
{
    var k = new MountainMaster.Kern.Spielkern(MountainMaster.Tests.Ort.Wurzel(), 5); k.Starte();
    var r = new MountainMaster.Kern.Zufall(21); var R = k.Koerperregeln;
    var kl = MountainMaster.Kern.NeuerKletterer.Gewuerfelt(k.Anlage, k.Kartei, r, 1980).Fertig(k.Kartei, r); kl.Eigenschaften.Clear();
    MountainMaster.Kern.Koerper Neu() => new(kl, R);
    // K046 bis K050: welche Verletzung, wie viele, welche Stufe
    foreach (var u in new[] { MountainMaster.Kern.Bewegung.Unfallursache.Sturz, MountainMaster.Kern.Bewegung.Unfallursache.Lawine })
        foreach (var folge in new[] { MountainMaster.Kern.Bewegung.Unfallfolge.Leicht, MountainMaster.Kern.Bewegung.Unfallfolge.Schwer })
        {
            var stufen = new SortedDictionary<int, int>(); var zahl = new SortedDictionary<int, int>(); var art = new Dictionary<string, int>(); const int N = 60000; int all = 0, doppelt = 0;
            for (int i = 0; i < N; i++)
            {
                var st = R.ZieheStufe(folge, r); stufen[(int)st] = stufen.GetValueOrDefault((int)st) + 1;
                var l = R.ZieheVerletzungen(u, st, r, false, false); zahl[(int)st * 10 + l.Count] = zahl.GetValueOrDefault((int)st * 10 + l.Count) + 1; if (l.Select(x => x.Item1).Distinct().Count() != l.Count) doppelt++;
                art[l[0].Item1.ToString()] = art.GetValueOrDefault(l[0].Item1.ToString()) + 1; all++;
            }
            Console.WriteLine($"{u} {folge}: Stufen {string.Join(" ", stufen.Select(x => $"{x.Key}:{100.0 * x.Value / N:0}"))}; Stufe*10+Zahl {string.Join(" ", zahl.Select(x => $"{x.Key}:{100.0 * x.Value / N:0}"))}; doppelt {doppelt}");
            Console.WriteLine("   erste: " + string.Join(", ", art.OrderByDescending(x => x.Value).Select(x => $"{x.Key} {100.0 * x.Value / all:0.0}")));
        }
    // K041: Heilzeiten
    foreach (var a in new[] { "Rippen", "Knie", "Beinbruch" }) Console.WriteLine($"Heildauer {a}: " + string.Join(" ", Enumerable.Range(1, 4).Select(st => { var z = Enum.Parse<MountainMaster.Kern.Zustandsart>(a); var x = Neu(); try { R.Verletze(x, z, (MountainMaster.Kern.Stufe)st); } catch { return "-"; } return R.Heildauer(z, (MountainMaster.Kern.Stufe)st).ToString(); })));
    // K042, K043: Abzug sinkt gleichmäßig, Rückfall
    { var x = Neu(); R.Verletze(x, MountainMaster.Kern.Zustandsart.Knie, MountainMaster.Kern.Stufe.Schwer); var t = new DateOnly(1980, 5, 1); var zeile = "";
      for (int d = 0; d <= 90; d += 15) { zeile += $" Tag {d}: Ausdauer -{R.GetType().Name.Length * 0 + x.Abzug(MountainMaster.Kern.Faehigkeit.Ausdauer):0.00}"; for (int j = 0; j < 15; j++) R.Tagesende(x, new MountainMaster.Kern.Tageslage(t = t.AddDays(1), 1000), r); } Console.WriteLine("Knie schwer:" + zeile); }
    { int rueck = 0; const int N = 40000; for (int i = 0; i < N; i++) { var x = Neu(); R.Verletze(x, MountainMaster.Kern.Zustandsart.Knie, MountainMaster.Kern.Stufe.Mittel); var m = new List<MountainMaster.Kern.Koerpermeldung>(); R.Tagesende(x, new MountainMaster.Kern.Tageslage(new DateOnly(1980, 5, 1), 1000, Bergtag: true), r, m); if (m.Any(z => z.Was == MountainMaster.Kern.Koerperereignis.Schlimmer)) rueck++; } Console.WriteLine($"Rückfall am ersten Bergtag {100.0 * rueck / N:0.0} % (soll 10)"); }
    // K051 bis K055: je Woche
    double Woche(Func<MountainMaster.Kern.Koerper> neu, Func<int, MountainMaster.Kern.Tageslage> tag, string was, int tage, int N, int vor = 0)
    {
        int n = 0; for (int i = 0; i < N; i++) { var x = neu(); var m = new List<MountainMaster.Kern.Koerpermeldung>(); for (int d = 0; d < vor + tage; d++) { m.Clear(); R.Tagesende(x, tag(d), r, m); if (d >= vor && m.Any(z => z.Zustand?.ToString() == was)) { n++; break; } if (d < vor && m.Any(z => z.Zustand?.ToString() == was)) { i--; n += 0; break; } } } return 100.0 * n / N;
    }
    var start = new DateOnly(1980, 5, 1);
    Console.WriteLine($"Durchfall je Woche: Anmarsch {Woche(Neu, d => new(start.AddDays(d), 2000, MountainMaster.Kern.Aufenthalt.Anmarsch), "Durchfall", 7, 20000):0.0} (soll 8), Basislager {Woche(Neu, d => new(start.AddDays(d), 2000, MountainMaster.Kern.Aufenthalt.Basislager), "Durchfall", 7, 20000):0.0} (soll 2)");
    // Durst: Tage ohne Wasser
    foreach (var grad in new[] { 10.0, 38.0 })
    {
        var x = Neu(); var aus = ""; for (int d = 1; d <= 6 && !x.Tot; d++) { R.Tagesende(x, new MountainMaster.Kern.Tageslage(start.AddDays(d), 1000, Wasser: false, GradMax: grad), r); aus += $" Tag{d}:{(x.Tot ? "tot" : x.Durst.ToString())}"; }
        Console.WriteLine($"Ohne Wasser bei {grad} Grad:{aus}");
    }
    // K055
    foreach (var alter in new[] { 30, 45, 55, 65 }) { var t = kl.Geburtstag.AddYears(alter).AddDays(2); var x = Neu(); Console.WriteLine($"Herzinfarkt je Jahr mit {alter}: {R.InfarktJeTag(x, t) * 365 * 100:0.000} %, Schlaganfall {R.SchlaganfallJeTag(x, t, 0) * 365 * 100:0.000} %"); }
    // K070: Wohnort
    foreach (var land in new[] { "GERMAN", "NEPALESE", "PAKISTANI", "JAPANESE" }.Where(k.Anlage.Laender.Contains))
    {
        var z = new Dictionary<string, int>(); const int N = 30000; for (int i = 0; i < N; i++) { var (ort, _) = k.Anlage.WuerfleHeimat(r, land); z[ort] = z.GetValueOrDefault(ort) + 1; }
        Console.WriteLine($"{land}: Städte {100.0 * z.Where(x => !x.Key.Contains("__")).Sum(x => x.Value) / N:0} %, " + string.Join(", ", z.OrderByDescending(x => x.Value).Take(4).Select(x => $"{x.Key} {100.0 * x.Value / N:0}")));
    }
    Console.WriteLine(string.Join(",", k.Anlage.Laender));
}

// Allein am Berg, einmal ohne und einmal mit dem Zug "Nie frei allein". Gezählt werden Kletterstellen (ab Wert 3) ohne Seil.
static void FreiAllein()
{
    var daten = MountainMaster.Tests.Welt.JahrTests.Daten;
    using var k = new MountainMaster.Kern.Spielkern(MountainMaster.Tests.Ort.Wurzel(), 1); k.Starte();
    var r = new Bewegungsregeln(daten["bewegung"], daten["entscheiden_am_berg"]);
    foreach (var f in MountainMaster.Tests.Entscheiden.Umkehrtouren.Alle)
        foreach (bool zug in new[] { false, true })
        {
            var t = f.Tour; int nr = 1, stufe = Math.Max(6, f.Passend);
            k.Betrete(t.Gegend); var welt = new WeltAmBerg(daten, k.Gelaende!, t.Jahr, 7000 + nr); var w = new Zufall($"frei|{t.Name}"); var u = Unterwegs.Baue(daten, welt); var g = welt.Gelaende;
            var leute = MountainMaster.Tests.Entscheiden.Umkehrtouren.Leute(f, welt, stufe, w, 1);
            var ich = leute[0]; var m = new Mitglied(ich.Geher, zug ? ich.Wesen | Wesen.NieFreiAllein : ich.Wesen & ~(Wesen.NieFreiAllein | Wesen.NieAllein)) { Karte = ich.Karte, Blick = ich.Blick, Ziel = ich.Ziel, Rationen = ich.Rationen, Spieler = true };
            var tag = new DateOnly(t.Jahr, t.Monate.Von, 15); var ziel = g.Route(t.Auf)!;
            while (!Wetter.GuterTag(welt.Wetter.Tag(welt.Zone, g.Z[ziel.Felder[^1]], tag))) tag = tag.AddDays(1);
            Func<int, bool> steht = welt.Jahr.Steht;
            var v = new Vorausschau(u, k.Koerperregeln, new Lagerregeln(daten["lager"]), new Entscheidungsregeln(daten["entscheiden_am_berg"]));
            var tour = new Bergtour(v, MountainMaster.Tests.Entscheiden.Umkehrtouren.E.Value, MountainMaster.Tests.Entscheiden.Umkehrtouren.G.Value, MountainMaster.Tests.Entscheiden.Umkehrtouren.L.Value, new Tourverlauf { Gegend = t.Gegend, Beginn = tag, BeginnUhr = t.Start, Ausgangspunkt = ziel.Felder[0] }, w);
            var gr = new Berggruppe { Auf = Weg.Auf(g, ziel, r, false, steht), Ab = Weg.Auf(g, g.Route(t.Ab)!, r, true, steht), Beginn = tag.ToDateTime(TimeOnly.MinValue).AddHours(t.Start), Nachziehen = t.Wand }; gr.Leute.Add(m);
            tour.Beginne(gr); int n = 0; while (tour.Schritt() && n++ < 4000) { }
            var kl = tour.Verlauf.Stuecke.Where(s => s.Wert >= 3).ToArray();
            Console.WriteLine($"{t.Name} | {(zug ? "Nie frei allein" : "ohne den Zug ")} | Kletterstellen {kl.Length}, davon ohne Seil {kl.Count(s => s.Seil == Seilart.OhneSeil)}, schwerste ohne Seil {kl.Where(s => s.Seil == Seilart.OhneSeil).Select(s => s.Wert).DefaultIfEmpty(0).Max()} | Felder {tour.Verlauf.Stuecke.Sum(s => s.Felder.Length)}");
        }
}

// Expedition ohne Funk: Was zeigt die Seite über die Gruppen, die nicht bei einem selbst sind?
static void OhneFunk(int saat)
{
    using var t = new MountainMaster.Tests.GanzeTour(saat);
    string Seite() => t.Drueber ?? t.Seite;
    t.Klick("neue_tour"); t.Klick("wuerfeln");
    t.Klick("gegend"); t.Klick("nehmen", ("gegend", "massiv_01_everest"), ("berg", ""));
    for (int j = 0; j < 8 && t.Werte.ToJsonString().Contains("Siege") == false; j++) t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
    Console.WriteLine("Stil gewählt");
    t.Klick("weiter"); t.Klick("team_wuerfeln"); t.Klick("weiter");
    Console.WriteLine("nach dem Team: " + Seite());
    if (Seite() == "packliste") t.Klick("los");
    for (int j = 0; j < 6 && Seite() == "frage"; j++) { Console.WriteLine("Frage: " + t.Werte["titel"]); t.Klick("antwort", ("nr", 0)); }
    Console.WriteLine("Seite: " + Seite() + ", Funk " + t.Kern.Expedition?.Funk);
    for (int j = 0; j < 0; j++) { if (Seite() == "frage") t.Klick("antwort", ("nr", 0)); else if (Seite() == "expedition" && t.Werte["jetzt"]!.AsArray().Count > 0) t.Klick("jetzt", ("nr", 0), ("knopf", 0)); else break; }
    Console.WriteLine("Seite " + Seite() + ", Expedition " + (t.Kern.Expedition != null) + ", Tag " + t.Kern.Expedition?.TagNr);
    if (t.Kern.Expedition is null) { Console.WriteLine(t.Werte.ToJsonString()[..Math.Min(1200, t.Werte.ToJsonString().Length)]); return; }
    t.Klick("seite", ("id", "planung")); var zeilen = t.Werte["zeilen"]?.ToJsonString() ?? ""; Console.WriteLine("Planung: " + zeilen[..Math.Min(1500, zeilen.Length)]);
    if (t.Kern.Expedition.Funk) t.Klick("aendern", ("id", "funk"));
    Console.WriteLine("Funk jetzt " + t.Kern.Expedition.Funk);
    t.Klick("seite", ("id", "expedition"));
    for (int i = 0; i < 40 && Seite() is "expedition" or "frage"; i++)
    {
        if (Seite() == "frage") { t.Klick("antwort", ("nr", 0)); continue; }
        var g = t.Werte["gruppen"]?.AsArray(); var ex = t.Kern.Expedition; if (ex is null) break;
        var orte = g?.Select(x => x!["ort"]!.GetValue<string>()).ToArray() ?? Array.Empty<string>();
        if (i > 3 && ex.Da.Any(l => l.Wo != ex.Leute.First(m => m.M.Spieler).Wo) || i == 39) { Console.WriteLine($"Tag {ex.TagNr}, Funk {ex.Funk}"); foreach (var x in g) Console.WriteLine($"  {x!["ort"]}: {string.Join("; ", x["leute"]!.AsArray().Select(l => $"{l!["name"]} ({l["text"]})"))} | {x["auftrag"]?.ToJsonString()}"); Console.WriteLine("  Ich: " + ex.Leute.First(l => l.M.Spieler).M.Nummer + " in Lager " + ex.Leute.First(l => l.M.Spieler).Wo + "; andere: " + string.Join(", ", ex.Da.Where(l => !l.M.Spieler).Select(l => l.M.Nummer + "=" + l.Wo))); break; }
        t.Klick("vorspulen", ("wie", "tag"));
    }
}
static void Ruhetage(int saat)
{
    using var t = new MountainMaster.Tests.GanzeTour(saat);
    string Seite() => t.Drueber ?? t.Seite;
    t.Klick("neue_tour"); t.Klick("wuerfeln");
    t.Klick("gegend"); t.Klick("nehmen", ("gegend", "massiv_01_everest"), ("berg", ""));
    for (int j = 0; j < 8 && t.Werte.ToJsonString().Contains("Siege") == false; j++) t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
    Console.WriteLine("Stil gewählt");
    t.Klick("weiter"); t.Klick("team_wuerfeln"); t.Klick("weiter");
    Console.WriteLine("nach dem Team: " + Seite());
    if (Seite() == "packliste") t.Klick("los");
    for (int j = 0; j < 6 && Seite() == "frage"; j++) { Console.WriteLine("Frage: " + t.Werte["titel"]); t.Klick("antwort", ("nr", 0)); }
    Console.WriteLine("Seite: " + Seite() + ", Funk " + t.Kern.Expedition?.Funk);
    for (int j = 0; j < 0; j++) { if (Seite() == "frage") t.Klick("antwort", ("nr", 0)); else if (Seite() == "expedition" && t.Werte["jetzt"]!.AsArray().Count > 0) t.Klick("jetzt", ("nr", 0), ("knopf", 0)); else break; }
    Console.WriteLine("Seite " + Seite() + ", Expedition " + (t.Kern.Expedition != null) + ", Tag " + t.Kern.Expedition?.TagNr);
    if (t.Kern.Expedition is null) { Console.WriteLine(t.Werte.ToJsonString()[..Math.Min(1200, t.Werte.ToJsonString().Length)]); return; }
    t.Klick("seite", ("id", "planung")); var zeilen = t.Werte["zeilen"]?.ToJsonString() ?? ""; Console.WriteLine("Planung: " + zeilen[..Math.Min(1500, zeilen.Length)]);
    if (t.Kern.Expedition.Funk) t.Klick("aendern", ("id", "funk"));
    Console.WriteLine("Funk jetzt " + t.Kern.Expedition.Funk);
    t.Klick("seite", ("id", "expedition"));
    for (int i = 0; i < 20 && Seite() is "expedition" or "frage"; i++)
    {
        if (Seite() == "frage") { t.Klick("antwort", ("nr", 0)); continue; }
        var ex = t.Kern.Expedition; if (ex is null) break;
        var vor = ex.Da.ToDictionary(l => l.M.Nummer, l => (l.M.Koerper.Energie, l.M.Koerper.Verfassung, l.Wo));
        t.Klick("vorspulen", ("wie", "tag"));
        foreach (var l in ex.Da.Where(l => l.Heute == MountainMaster.Kern.Leiten.Tagwerk.Ruhen && vor.ContainsKey(l.M.Nummer)).Take(2))
            Console.WriteLine($"Tag {ex.TagNr}: Lager {vor[l.M.Nummer].Wo} Ruhetag, Energie {vor[l.M.Nummer].Energie:0} auf {l.M.Koerper.Energie:0}, Verfassung {vor[l.M.Nummer].Verfassung:0.0} auf {l.M.Koerper.Verfassung:0.0}");
    }
}
static void Verschwiegen(int saat)
{
    using var t = new MountainMaster.Tests.GanzeTour(saat);
    string Seite() => t.Drueber ?? t.Seite;
    t.Klick("neue_tour"); t.Klick("wuerfeln");
    t.Klick("gegend"); t.Klick("nehmen", ("gegend", "massiv_01_everest"), ("berg", ""));
    for (int j = 0; j < 8 && t.Werte.ToJsonString().Contains("Siege") == false; j++) t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
    Console.WriteLine("Stil gewählt");
    t.Klick("weiter"); t.Klick("team_wuerfeln"); t.Klick("weiter");
    Console.WriteLine("nach dem Team: " + Seite());
    if (Seite() == "packliste") t.Klick("los");
    for (int j = 0; j < 6 && Seite() == "frage"; j++) { Console.WriteLine("Frage: " + t.Werte["titel"]); t.Klick("antwort", ("nr", 0)); }
    Console.WriteLine("Seite: " + Seite() + ", Funk " + t.Kern.Expedition?.Funk);
    for (int j = 0; j < 0; j++) { if (Seite() == "frage") t.Klick("antwort", ("nr", 0)); else if (Seite() == "expedition" && t.Werte["jetzt"]!.AsArray().Count > 0) t.Klick("jetzt", ("nr", 0), ("knopf", 0)); else break; }
    Console.WriteLine("Seite " + Seite() + ", Expedition " + (t.Kern.Expedition != null) + ", Tag " + t.Kern.Expedition?.TagNr);
    if (t.Kern.Expedition is null) { Console.WriteLine(t.Werte.ToJsonString()[..Math.Min(1200, t.Werte.ToJsonString().Length)]); return; }
    t.Klick("seite", ("id", "planung")); var zeilen = t.Werte["zeilen"]?.ToJsonString() ?? ""; Console.WriteLine("Planung: " + zeilen[..Math.Min(1500, zeilen.Length)]);
    if (t.Kern.Expedition.Funk) t.Klick("aendern", ("id", "funk"));
    Console.WriteLine("Funk jetzt " + t.Kern.Expedition.Funk);
    t.Klick("seite", ("id", "expedition"));
    for (int i = 0; i < 40 && Seite() is "expedition" or "frage"; i++)
    {
        if (Seite() == "frage") { t.Klick("antwort", ("nr", 0)); continue; }
        var ex = t.Kern.Expedition; if (ex is null) break;
        var still = ex.Da.Where(l => !l.Bekannt && !l.M.Spieler && l.M.Koerper.Hoehenkrankheit >= 24 && l.M.Koerper.Hoehenkrankheit < 46).ToArray();
        if (still.Length > 0)
        {
            Console.WriteLine($"Tag {ex.TagNr}: verschwiegen bei " + string.Join(", ", still.Select(l => $"Nr {l.M.Nummer} ({l.M.Koerper.Hoehenkrankheit:0}, Lager {l.Wo})")) + "; zugegeben: " + ex.Da.Count(l => l.Bekannt));
            foreach (var x in t.Werte["gruppen"]!.AsArray()) Console.WriteLine($"  {x!["ort"]}: " + string.Join("; ", x["leute"]!.AsArray().Where(l => l!["art"]!.GetValue<string>() != "ok").Select(l => $"{l!["name"]} ({l["text"]})")));
            break;
        }
        t.Klick("vorspulen", ("wie", "tag"));
    }
}

// Imja Tse im Alpinstil: Gibt es auf der Zielseite die Zeile für Hochträger?
static void Traegerzeile()
{
    using var t = new MountainMaster.Tests.GanzeTour(3);
    t.Klick("neue_tour"); t.Klick("gegend"); t.Klick("nehmen", ("gegend", "massiv_01_everest"), ("berg", "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_IMJA_TSE"));
    string Zeilen() => string.Join("; ", t.Werte["zeilen"]!.AsArray().Select(z => $"{z!["id"]}={z["wert"]}"));
    Console.WriteLine(Zeilen());
    for (int i = 0; i < 9 && !Zeilen().Contains("stil=Alpine style"); i++) t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
    Console.WriteLine(Zeilen());
    for (int i = 0; i < 4; i++) { t.Klick("zeile_aendern", ("zeile", "traeger"), ("richtung", 1)); Console.WriteLine($"Klick {i + 1}: Seite {t.Seite}; " + Zeilen()); }
}

// Zweite Meinung zu einer Stelle: Ich schätze "unsicher", der andere war "ziemlich sicher" und erzählt. Wird meine Spanne enger?
static void ZweiteMeinung()
{
    var daten = MountainMaster.Tests.Welt.JahrTests.Daten; var berg = new Gelaende(Massiv.Lade(MountainMaster.Tests.Ort.Karte("massiv_01_everest")!, new LadeBericht())!).Berg;
    var regeln = new MountainMaster.Kern.Welt.Wissensregeln(daten["wissen_und_wege"], daten["wissen_lernen"]);
    var ich = new MountainMaster.Kern.Welt.EigeneKarte(berg, "ich"); var er = new MountainMaster.Kern.Welt.EigeneKarte(berg, "er");
    int feld = Enumerable.Range(0, berg.N).First(f => berg.Schwer[f] == 5);
    var blick = new MountainMaster.Kern.Welt.Blick(5, 5, 5, 5, MountainMaster.Kern.Welt.Zug.Keiner);
    string Zeige(double mitte) { var s = new double[berg.N]; s[feld] = mitte; var a = ich.Anzeige(feld, blick, regeln, s); return $"{a.Stufe}, {a.Von} bis {a.Bis}"; }
    ich.Lerne(new[] { feld }, 1); er.Lerne(new[] { feld }, 2);
    Console.WriteLine("vorher: " + Zeige(5)); ich.ErzaehltVon(er); Console.WriteLine("nach dem Erzählen: " + Zeige(5));
}

// Schneegefahr: Bleibt sie auf der eigenen Karte, auch wenn es seither geschneit hat? (K385)
static void Schneewissen()
{
    var daten = MountainMaster.Tests.Welt.JahrTests.Daten;
    var gel = new Gelaende(Massiv.Lade(MountainMaster.Tests.Ort.Karte(MountainMaster.Tests.Ort.Eiger)!, new LadeBericht())!);
    var welt = new MountainMaster.Kern.Welt.WeltAmBerg(daten, gel, 1966, 5);
    var u = MountainMaster.Kern.Bewegung.Unterwegs.Baue(daten, welt); var g = u.Rechnung.G;
    var eig = new MountainMaster.Kern.Eigenschaften(daten["eigenschaften_verteilung"], daten["kuerzel"]);
    var k = new MountainMaster.Kern.Kletterer { Nummer = 1, Vorname = "Probe", Geburtstag = new DateOnly(1935, 1, 1) };
    var er = new MountainMaster.Kern.Bewegung.Geher(k, new MountainMaster.Kern.Koerper(k, new MountainMaster.Kern.Koerperregeln(daten, eig)), null) { KenntWeg = true };
    var tage = Enumerable.Range(0, 120).Select(i => new DateOnly(1966, 1, 1).AddDays(i)).ToArray();
    var felder = Enumerable.Range(0, g.N).Where(i => i % 7 == 0).ToArray();
    foreach (int f in felder)
    {
        var werte = tage.Select(d => u.Gefahren.Echt(f, d, 10).LawineLoesen).ToArray();
        int leise = Array.FindIndex(werte, w => w > 0 && w < 0.00002); if (leise < 0) continue;
        int laut = Array.FindIndex(werte, leise + 10, w => w >= 0.001); if (laut < 0) continue;
        var karte = new MountainMaster.Kern.Welt.EigeneKarte(g.Berg, "er"); karte.Geklettert(new[] { f });
        Console.WriteLine($"gesehen am {tage[leise]}: {u.Gefahren.Gesehen(f, tage[leise], 10, er, karte).LawineLoesen}");
        Console.WriteLine($"ohne neues Hinschauen am {tage[laut]}: weiß er {u.Gefahren.Gesehen(f, tage[laut], 10, er, karte).LawineLoesen}, echt {u.Gefahren.Echt(f, tage[laut], 10).LawineLoesen}");
        return;
    }
    Console.WriteLine("kein passendes Feld");
}

// Wie breit ist ein Gratfeld? (K398, P114: 10 bis 20 Meter)
static void Gratbreite()
{
    var g = new Gelaende(Massiv.Lade(MountainMaster.Tests.Ort.Karte(MountainMaster.Tests.Ort.Eiger)!, new LadeBericht())!);
    var breiten = new List<double>();
    for (int f = 0; f < g.N; f++)
    {
        if (g.Grat[f] == 0) continue;
        // Länge eines Gratfelds: halber Weg zu den zwei nächsten Gratnachbarn, Breite ist Fläche durch Länge
        var d = g.Nachbarn(f).ToArray().Where(n => g.Grat[n] != 0).Select(n => Math.Sqrt(Math.Pow(g.X[n] - g.X[f], 2) + Math.Pow(g.Y[n] - g.Y[f], 2))).OrderBy(x => x).Take(2).ToArray();
        if (d.Length == 2) breiten.Add(g.Flaeche[f] / ((d[0] + d[1]) / 2));
    }
    breiten.Sort();
    Console.WriteLine($"Gratfelder {breiten.Count}; Breite in Metern: Viertel {breiten[breiten.Count / 4]:0}, Mitte {breiten[breiten.Count / 2]:0}, drei Viertel {breiten[breiten.Count * 3 / 4]:0}");
}

static void Gratflaeche()
{
    var g = new Gelaende(Massiv.Lade(MountainMaster.Tests.Ort.Karte(MountainMaster.Tests.Ort.Eiger)!, new LadeBericht())!);
    var a = Enumerable.Range(0, g.N).Where(f => g.Grat[f] != 0).Select(f => (double)g.Flaeche[f]).OrderBy(x => x).ToArray();
    var d = Enumerable.Range(0, g.N).Where(f => g.Grat[f] != 0).SelectMany(f => g.Nachbarn(f).ToArray().Where(n => g.Grat[n] != 0).Select(n => Math.Sqrt(Math.Pow(g.X[n] - g.X[f], 2) + Math.Pow(g.Y[n] - g.Y[f], 2)))).OrderBy(x => x).ToArray();
    Console.WriteLine($"Fläche Mitte {a[a.Length / 2]:0} m2, Abstand zum Gratnachbarn Mitte {d[d.Length / 2]:0} m, Werte von grat: " + string.Join(",", g.Grat.Distinct().OrderBy(x => x)));
}
