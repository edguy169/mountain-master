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
