using System.Collections.Concurrent;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.AndereTeams;
using MountainMaster.Tests.Bewegung;

namespace MountainMaster.Tests.Gefahren;

/// <summary>Was ein Beben am Berg macht (LAWINEN L6).</summary>
public static class BebenTests
{
    /// <summary>In dieser Welt bebt es genau zu diesen Zeiten und sonst nie, statt nach dem Kalender.</summary>
    internal static Beben Setze(WeltAmBerg w, DateTime um, Bebenstaerke s = Bebenstaerke.Stark, bool dazu = false)
    {
        string lage = w.Wetter.Zone(w.Zone).Lage; var b = new Beben(lage, DateOnly.FromDateTime(um), um.TimeOfDay.TotalHours, s, false); var jahre = (ConcurrentDictionary<(string Lage, int Jahr), Beben[]>)typeof(Erdbeben).GetField("_jahre", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(w.Erdbeben)!;
        // Auch dort, wo es sonst nie bebt
        var gruppe = (System.Collections.IDictionary)typeof(Erdbeben).GetField("_gruppe", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(w.Erdbeben)!; gruppe[lage] = gruppe["HIMALAYA_EAST"];
        for (int j = um.Year - 1; j <= um.Year + 1; j++) { var alt = dazu && jahre.TryGetValue((lage, j), out var x) ? x : Array.Empty<Beben>(); jahre[(lage, j)] = j == um.Year ? alt.Append(b).ToArray() : alt; } return b;
    }
    private static Beben Neu(Unterwegs u, int tag, double uhr, Bebenstaerke s) => new(u.Welt.Wetter.Zone(u.Welt.Zone).Lage, new DateOnly(u.Welt.Jahr.Jahr, 1, 1).AddDays(tag), uhr, s, false);

    /// <summary>Jeder Hang und jeder Eisabbruch bekommt genau einmal seine Chance, je Stufe und Stärke wie in den Daten.</summary>
    [Pruefung]
    public static void So_viele_gehen_ab_wie_in_den_Daten()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 3); var g = u.Rechnung.G; var v = u.Rechnung.V; int abbrueche = u.Bebt(Neu(u, 40, 1, Bebenstaerke.Mittel)).Eisabbrueche;
        foreach (var staerke in new[] { Bebenstaerke.Mittel, Bebenstaerke.Stark })
        {
            var w = u.Welt.Beben.Von(staerke); double[] soll = new double[4], ist = new double[4], zahl = new double[4]; double eis = 0; int n = 0;
            for (int tag = 5; tag < 360; tag += 12) for (int k = 0; k < 2; k++)
            {
                LawinenflaecheTests.Voll(u); u.Welt.Bebenstaende.Clear(); var b = Neu(u, tag, 10 + k * .5, staerke); var schnee = v.Schnee(b.Tag, b.Uhr); var stufen = u.Gefahren.Haenge.Alle.ToDictionary(h => h, h => { int f = u.Gefahren.Haenge.Feld(h); double neu = schnee.Neuschnee(f); return neu >= 1 || g.Z[f] >= v.Schneegrenze(b.Tag.Month) && !u.Welt.Schnee.AltFest(u.Welt.Schnee.Hoehenstufe(g.Z[f]), b.Tag) ? (int)u.Welt.Schnee.LawinenstufeBei(neu) : -1; });   // EICHEN-Q: lange gefrorener alter Schnee ist fest
                foreach (int s in stufen.Values) if (s >= 0) { zahl[s]++; soll[s] += w.Hang[s]; } var x = u.Bebt(b); n++; eis += x.Eisabbrueche; foreach (var (h, s) in x.Haenge) { Ist.Gleich(stufen[h], (int)s, "die Stufe des Hangs in dieser Minute"); ist[(int)s]++; }
            }
            Console.WriteLine($"       {staerke}: Hänge je Stufe {string.Join(", ", Enumerable.Range(0, 4).Select(s => $"{ist[s]} von {zahl[s]} (erwartet {soll[s]:0.0})"))}; Eisabbrüche je Beben {eis / n:0.0}"); for (int s = 0; s < 4; s++) BewegungHilfe.Nahe(soll[s], ist[s], 4.5 * Math.Sqrt(soll[s]) + 1, "so viele Hänge der Stufe " + s);
            double felder = Enumerable.Range(0, g.N).Where(f => g.Serac[f] > 0).Select(f => ((int)Math.Floor(g.X[f] / u.Welt.Beben.EisabbruchM), (int)Math.Floor(g.Y[f] / u.Welt.Beben.EisabbruchM))).Distinct().Count(); BewegungHilfe.Nahe(felder * w.Eis * n, eis, 4.5 * Math.Sqrt(felder * w.Eis * n) + 1, "so viele Eisabbrüche");
        }
    }

    /// <summary>45 Leute in einem Lager unter einem Eisabbruch, mittleres Beben: Es kommt selten, trifft dann aber fast alle.</summary>
    [Pruefung]
    public static void Ein_ganzes_Lager_unter_dem_Eis()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 3); var g = u.Rechnung.G; int feld = BewegungHilfe.Feld(g, f => g.Serac[f] > 0 && g.Steil[f] < 25 && g.LawinenRichtung[f] == 0 && g.LawinenHang[f] == 0 && g.Stein[f] == 0); var leute = LawinenflaecheTests.Leute(u, 45); var w = new Zufall("lager"); int kam = 0; double verletzt = 0;
        for (int i = 0; i < 2000; i++)
        {
            u.Welt.Bebenstaende.Clear(); var b = Neu(u, 150 + i % 60, 6 + i / 60 * .1, Bebenstaerke.Mittel); var s = new Bebenstand { Was = b }; u.Welt.Bebenstaende.Add(s); if (u.Trifft(s, feld) is not { Eis: true }) continue; kam++;
            verletzt += u.ImBeben(leute, s, feld, w).Stuecke.Count(x => x.Unfaelle.Any(y => y.Ursache == Unfallursache.Eisschlag)) / 45.0;
        }
        Console.WriteLine($"       2000 mittlere Beben: {kam} mal bricht der Abbruch, dann trifft es {100 * verletzt / Math.Max(1, kam):0} % der Leute"); BewegungHilfe.Nahe(.015 * 2000, kam, 25, "selten"); Ist.Wahr(kam > 0 && verletzt / kam > .9, "dann fast das ganze Lager");
    }

    /// <summary>Ein Basislager neben den Bahnen: Ohne Beben kommt dort nie eine Lawine an, bei einem mittleren auch nicht. Bei einem starken laufen sie weiter aus, dann reicht es manchmal.</summary>
    [Pruefung]
    public static void Stark_reicht_es_bis_in_sonst_sichere_Lager()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 3); var g = u.Rechnung.G; var bahn = Enumerable.Range(0, g.N).Where(f => g.LawinenRichtung[f] != 0).ToArray();
        var plaetze = Enumerable.Range(0, g.N).Where(f => g.Steil[f] < 20 && g.LawinenRichtung[f] == 0 && g.LawinenHang[f] == 0 && Enumerable.Range(0, 4).All(s => g.Lawinen[s][f] == 0)).Where((_, i) => i % 150 == 0).Where(f => bahn.Any(x => Math.Abs((double)g.X[x] - g.X[f]) < 1000 && Math.Abs((double)g.Y[x] - g.Y[f]) < 1000)).Take(60).ToArray(); Ist.Wahr(plaetze.Length > 20, "genug Plätze");
        int Trifft(Bebenstaerke st) { int n = 0; for (int tag = 5; tag < 120; tag += 3) { u.Welt.Bebenstaende.Clear(); LawinenflaecheTests.Voll(u); var s = u.Bebt(Neu(u, tag, 9, st)); foreach (int f in plaetze) if (u.Trifft(s, f) is { Hang: not 0 }) n++; } return n; }
        int mittel = Trifft(Bebenstaerke.Mittel), stark = Trifft(Bebenstaerke.Stark); double ganz = plaetze.Length * 39; Console.WriteLine($"       {plaetze.Length} Plätze bis 1 km neben den Bahnen, je 39 Beben: mittel {mittel}, stark {stark} ({100 * stark / ganz:0.00} %)"); Ist.Gleich(0, mittel, "mittel nie"); Ist.Wahr(stark > 0 && stark < ganz * .2, "stark manchmal");
        Ist.Wahr(plaetze.All(f => Enumerable.Range(0, 12).All(m => u.Gefahren.LawinenJeTag(f, new DateOnly(1966, m + 1, 5), 12) == 0)), "ohne Beben nie");
    }

    /// <summary>Wer zuerst fragt, ist egal, und nach dem Laden ist es dasselbe Beben, auch mitten darin.</summary>
    [Pruefung]
    public static void Fuer_alle_dasselbe_auch_nach_dem_Laden()
    {
        string Text(Unterwegs u, Beben b) { var s = u.Bebt(b); var g = u.Rechnung.G; return s.Eisabbrueche + "|" + string.Join(",", s.Haenge.Select(p => $"{p.Key}:{(int)p.Value}")) + "|" + string.Join(",", Enumerable.Range(0, g.N).Where(f => f % 61 == 0).Select(f => u.Trifft(s, f)).Where(t => t is not null)); }
        var a = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 3); var b = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 3); var beben = Neu(a, 40, 9.3, Bebenstaerke.Stark); string eins = Text(a, beben); Ist.Wahr(eins.Length > 40, "es ist etwas passiert"); b.Bebt(Neu(b, 39, 4, Bebenstaerke.Mittel)); Ist.Gleich(eins, Text(b, beben), "gleich, was vorher war");
        // Die erste Gruppe ist schon getroffen worden, ihr Hang ist leer. Nach dem Laden sieht die zweite dasselbe
        var g = a.Rechnung.G; var stand = a.Bebt(beben); int feld = Enumerable.Range(0, g.N).First(f => a.Trifft(stand, f) is { Hang: not 0 }); a.ImBeben(LawinenflaecheTests.Leute(a, 2), stand, feld, new Zufall("x")); Ist.Wahr(a.Welt.Schnee.Lage(beben.Tag, 12).Abgegangen(a.Trifft(stand, feld)!.Value.Hang), "der Hang ist leer");
        var c = Unterwegs.Baue(Welt.JahrTests.Daten, WeltAmBerg.Laden(a.Welt.Speichern(), Welt.JahrTests.Daten, g)); Ist.Gleich(eins, Text(c, beben), "nach dem Laden dasselbe"); Ist.Gleich(a.Welt.Speichern().ToJsonString(), c.Welt.Speichern().ToJsonString(), "und derselbe Spielstand");
    }

    /// <summary>Wer ohne Seil im steilen Fels ist, stürzt manchmal ab, wer gesichert ist oder sitzt, nicht.</summary>
    [Pruefung]
    public static void Ohne_Seil_faellt_mancher()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1990, 3); var g = u.Rechnung.G; int f = BewegungHilfe.Feld(g, i => g.Fels[i] >= 3 && g.Steil[i] >= 55 && g.Stein[i] == 0 && g.Serac[i] == 0 && g.LawinenRichtung[i] == 0 && g.LawinenHang[i] == 0); int flach = BewegungHilfe.Feld(g, i => g.Fels[i] >= 3 && g.Steil[i] is < 50 and > 30 && g.Stein[i] == 0 && g.Serac[i] == 0 && g.LawinenRichtung[i] == 0 && g.LawinenHang[i] == 0); var w = new Zufall("ohne");
        double Faellt(int feld, Seilart seil, Bebenstaerke s, bool sitzt = false) { int n = 0; const int N = 6000; for (int i = 0; i < N; i++) { var l = LawinenflaecheTests.Leute(u, 1, 5, true); var st = BewegungHilfe.An(g, feld, 40, 40); var stand = new Bebenstand { Was = Neu(u, 200, 10, s) }; if (u.ImBeben(l, stand, feld, w, sitzt ? null : st, new Vorgehen { Seil = seil }, .5).Stuecke[0].Unfaelle.Any(x => x.Grund == Sturzgrund.Beben)) n++; } return (double)n / N; }
        BewegungHilfe.Nahe(.03, Faellt(f, Seilart.OhneSeil, Bebenstaerke.Stark), .01, "stark"); BewegungHilfe.Nahe(.005, Faellt(f, Seilart.OhneSeil, Bebenstaerke.Mittel), .004, "mittel"); Ist.Gleich(0.0, Faellt(f, Seilart.Gesichert, Bebenstaerke.Stark), "gesichert"); Ist.Gleich(0.0, Faellt(f, Seilart.OhneSeil, Bebenstaerke.Stark, true), "wer sitzt"); Ist.Gleich(0.0, Faellt(flach, Seilart.OhneSeil, Bebenstaerke.Stark), "im flacheren Fels");
    }

    /// <summary>Alle Teams spüren es zur selben Minute. Der Spieler darf wählen, bei den anderen bleibt höchstens jedes dritte Team am Berg.</summary>
    [Pruefung]
    public static void Alle_spueren_es_und_die_meisten_gehen()
    {
        int blieb = 0, alle = 0, gefragt = 0, runter = 0; for (int i = 0; i < 4; i++)
        {
            using var k = TeamHilfe.Kern(1966, 9 + i); var tag = TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1)); var um = TeamHilfe.Um(tag, 6.2); Setze(k.Welt!, um); var t = TeamHilfe.Spieler(k, TeamHilfe.Westflanke, tag, 4, 7, Spielweise.BeiGefahr); var x = k.BeginneMitAnderen(tag, false); var teams = Enumerable.Range(0, 6).Select(_ => k.LegeTeamAn(TeamHilfe.Leute(k, 2, 7), TeamHilfe.Westflanke, tag, beginn: TeamHilfe.Um(tag, 4))).ToArray();
            var gespuert = new HashSet<Kern.AndereTeams.Team>(); x.NachSchritt = (team, g) => { if (g.Beben is { } b) { Ist.Wahr(Bebenstand.Wann(b) == um, "dieselbe Minute"); gespuert.Add(team); } };
            // Alles außer dem Beben entscheidet hier das Spiel
            bool Weiter(DateTime bis) { if (t.Frage is { } f) t.Antworte(f.Rat.Nr); else if (t.Notfrage is { } q) t.AntworteNotfall(q.Rat); else if (x.Frage is not null) x.AntworteSelbst(); else return k.SchrittAmBerg(bis) || t.Frage is not null || t.Notfrage is not null || x.Frage is not null; return true; }
            for (int n = 0; n < 600 && t.Frage is not { Lage: Lagenart.Beben } && Weiter(TeamHilfe.Um(tag, 24)); n++) { }
            if (t.Frage is { Lage: Lagenart.Beben } frage) { gefragt++; var was = frage.Moeglich.Select(m => m.Art).ToArray(); Ist.Wahr(was.Contains(Was.Weiter) && was.Contains(Was.Umkehren) && (was.Contains(Was.Warten) || was.Contains(Was.Biwak)), "weiter, warten oder absteigen, hier " + string.Join(", ", was)); Ist.Wahr(t.Ereignisse.Any(e => e.Kennung == "berg.beben_stark"), "und die Meldung"); t.Antworte(Array.IndexOf(was, Was.Umkehren)); Ist.Wahr(t.Gruppen[0].Beben is null, "damit ist es beschlossen"); if (t.Gruppen.Any(g => g.Abwaerts && g.Leute.Any(l => l.Spieler))) runter++; }
            for (int n = 0; n < 600 && Weiter(TeamHilfe.Um(tag, 9)); n++) { }
            foreach (var team in teams) if (gespuert.Contains(team) && team.Tour!.Gruppen.Any(g => g.Leute.Any(l => l.Lebt))) { alle++; if (team.Tour!.Gruppen.Any(g => !g.Abwaerts || g.WarOben)) blieb++; } Ist.Wahr(gespuert.Count >= 5, $"alle spüren es ({gespuert.Count})");
        }
        Console.WriteLine($"       {alle} Teams, {blieb} gehen weiter hinauf, der Spieler wurde {gefragt} mal gefragt und stieg {runter} mal ab"); Ist.Wahr(alle >= 16 && blieb <= alle * .5, "die meisten gehen"); Ist.Wahr(gefragt >= 3 && runter == gefragt, "der Spieler entscheidet selbst");
        // Über viele Leiter höchstens jedes dritte
        using var kk = TeamHilfe.Kern(); var u = kk.Unterwegs; int weiter = 0; const int N = 4000; for (int i = 0; i < N; i++) if (!u.BrichtNachBebenAb(Neu(u, i % 300, 5, Bebenstaerke.Stark), (i % 8) switch { 0 => Wesen.Waghalsig, 1 or 2 => Wesen.Vorsichtig, _ => Wesen.Keines }, i)) weiter++; Ist.Wahr(weiter < N * .345, $"höchstens jedes dritte ({weiter} von {N})"); Ist.Wahr(!u.BrichtNachBebenAb(Neu(u, 5, 5, Bebenstaerke.Mittel), Wesen.Vorsichtig, 3), "nach einem mittleren geht es weiter");
    }

    private static Spielkern Geladen(Spielkern k) { var neu = KletterHilfe.Neu(1); neu.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Spielstand>(System.Text.Json.JsonSerializer.Serialize(k.Speicherstand()))!); return neu; }
    /// <summary>Mitten in der Frage nach dem Beben gespeichert und geladen, geht es genauso weiter.</summary>
    [Pruefung]
    public static void Mitten_im_Beben_gespeichert()
    {
        int geprueft = 0; for (int i = 0; i < 4 && geprueft < 2; i++)
        {
            var k = TeamHilfe.Kern(1966, 9 + i); try
            {
                var tag = TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1)); var um = TeamHilfe.Um(tag, 6.2); Setze(k.Welt!, um); TeamHilfe.Spieler(k, TeamHilfe.Westflanke, tag, 4, 7, Spielweise.BeiGefahr); k.BeginneMitAnderen(tag, false); for (int n = 0; n < 3; n++) k.LegeTeamAn(TeamHilfe.Leute(k, 2, 7), TeamHilfe.Westflanke, tag, beginn: TeamHilfe.Um(tag, 4));
                // Einmal laden, bevor es losgeht. Die Tour aus dem Helfer der Prüfungen ist sonst nicht ganz dieselbe wie eine aus dem Spielstand
                { var vorher = k; k = Geladen(vorher); vorher.Dispose(); Setze(k.Welt!, um); }
                bool Weiter(Spielkern q) { var t = q.Bergtour!; if (t.Frage is { } f) { t.Antworte(f.Rat.Nr); return true; } if (t.Notfrage is { } z) { t.AntworteNotfall(z.Rat); return true; } return q.SchrittAmBerg(TeamHilfe.Um(tag, 12)); }
                for (int n = 0; n < 400 && k.Bergtour!.Frage is not { Lage: Lagenart.Beben }; n++) if (!Weiter(k)) break; if (k.Bergtour!.Frage is not { Lage: Lagenart.Beben } mein) continue; geprueft++;
                var neu = Geladen(k); Setze(neu.Welt!, um); using (neu)
                {
                    Ist.Wahr(neu.Bergtour!.Frage is { Lage: Lagenart.Beben } f && f.Moeglich.Select(m => m.Art).SequenceEqual(mein.Moeglich.Select(m => m.Art)), "dieselbe Frage mit denselben Antworten"); for (int n = 0; n < 400 && Weiter(k); n++) { } for (int n = 0; n < 400 && Weiter(neu); n++) { }
                    string Ende(Spielkern q) => System.Text.Json.JsonSerializer.Serialize(q.Speicherstand()); string a = Ende(k), b = Ende(neu); int ab = 0; while (ab < Math.Min(a.Length, b.Length) && a[ab] == b[ab]) ab++; Ist.Wahr(a == b, $"danach geht es genauso weiter, anders ab: {a[Math.Max(0, ab - 150)..Math.Min(a.Length, ab + 80)]} | {b[Math.Max(0, ab - 20)..Math.Min(b.Length, ab + 80)]}");
                }
            }
            finally { k.Dispose(); }
        }
        Ist.Wahr(geprueft >= 1, "mindestens einmal gefragt");
    }

    /// <summary>In den zehn Tagen nach einem starken Beben ist ein Hubschrauber viermal seltener frei. Sonst kommt er wie immer.</summary>
    [Pruefung]
    public static void Danach_fehlen_die_Hubschrauber()
    {
        var w = new Zufall("flug"); double Frei(double stundenDanach, Bebenstaerke s) { var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1990, 3); var um = new DateTime(1990, 7, 5, 8, 0, 0); Setze(u.Welt, um, s); int n = 0; for (int i = 0; i < 4000; i++) { var jetzt = um.AddHours(stundenDanach); var ab = jetzt.AddHours(3); var da = u.HubschrauberFrei(ab, jetzt, w); if (da == ab) n++; else Ist.Wahr(da == um.AddDays(10), "sonst gleich nach diesen Tagen"); } return n / 4000.0; }
        BewegungHilfe.Nahe(.25, Frei(20, Bebenstaerke.Stark), .03, "am nächsten Tag"); BewegungHilfe.Nahe(.25, Frei(200, Bebenstaerke.Stark), .03, "nach acht Tagen"); Ist.Gleich(1.0, Frei(24 * 11, Bebenstaerke.Stark), "nach elf Tagen wie immer"); Ist.Gleich(1.0, Frei(20, Bebenstaerke.Mittel), "nach einem mittleren wie immer"); Ist.Gleich(1.0, Frei(-5, Bebenstaerke.Stark), "vorher weiß es keiner");
    }

    /// <summary>In der Expedition gilt derselbe Kalender. Der Leiter bricht meistens ab, der Spieler wird gefragt, und getroffene Lager gibt es nicht mehr.</summary>
    [Pruefung]
    public static void Auf_der_Expedition()
    {
        int schluss = 0, zahl = 0, gefragt = 0, weg = 0, ruhen = 0; var feld = typeof(Bebenregeln).GetField("_stark", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        for (int i = 0; i < 14; i++)
        {
            // Bei den letzten geht alles ab, was abgehen kann, damit auch Lager getroffen werden
            bool alles = i >= 10, spieler = i % 5 == 4; using var k = TeamHilfe.Kern(1966, 20 + i); var regeln = k.Welt!.Beben; var echt = (Bebenregeln.Werte)feld.GetValue(regeln)!; if (alles) feld.SetValue(regeln, echt with { Hang = new[] { 1.0, 1, 1, 1 }, Eis = 1 }); try { var tag = new DateOnly(1966, 7, 4); var leute = TeamHilfe.Leute(k, 5, 6).Select((n, j) => { var m = k.Mitglied(n, Ausstattung.Neueste(k.Welt!.Jahr, BewegungHilfe.Alles)); return j == 0 && spieler ? new Mitglied(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Spieler = true, Ziel = Zielgewicht.Gross } : m; }).ToArray(); var ht = new HashSet<int>();
            Setze(k.Welt!, TeamHilfe.Um(tag.AddDays(4), i % 2 == 0 ? 23 : 10)); var gl = k.Gelaende!; var route = gl.Route("ROUTE_EIGER_WEST_FLANK")!;
            // Seit EICHEN-Q zelten sie nicht mehr dort, wo etwas herunterkommt. Für die Probe steht das Lager deshalb mit Absicht unter einem Hang
            var unterHang = alles ? route.Felder.Skip(1).SkipLast(1).Where(f => gl.LawinenRichtung[f] != 0 || gl.LawinenHang[f] != 0).ToArray() : null;
            if (k.PlaneExpedition(leute[0].Nummer, leute, ht, Kern.Linien.Linie.Aus(route), tag, lagerFelder: unterHang is { Length: > 0 } ? unterHang : null) is not { } v) continue; var x = k.BeginneExpedition(v, leute, ht, leute[0].Nummer, tag, 30, 2); while (x.Stand == Expeditionsstand.Laeuft && x.Heute <= tag.AddDays(4)) { if (x.LagerFrage is not null || x.AlleinFrage) break; k.RechneTag(); }
            if (x.Heute <= tag.AddDays(4)) continue; Ist.Wahr(x.Ereignisse.Any(e => e.Kennung == "berg.beben_stark"), "die Expedition spürt es"); int fort = x.Ereignisse.Count(e => e.Kennung == "berg.lager_weg"); weg += fort; Ist.Wahr(fort <= x.Lager.Skip(1).Count(l => !l.Steht), "jedes Lager verschwindet nur einmal");
            foreach (var l in x.Lager.Skip(1).Where(l => l.Feld >= 0 && k.Unterwegs.Trifft(k.Welt!.Bebenstaende.Single(), l.Feld) is not null)) Ist.Wahr(!l.Steht && l.MaterialKg == 0 && l.Rationen == 0, "wo etwas darüberkam, steht kein Lager mehr");
            // Bis zum Abend des Bebentags kann keiner fragen, ab dem Morgen danach bleiben sie drei Tage unten
            if (!x.ZiehtAb && x.Stand == Expeditionsstand.Laeuft) { ruhen++; Ist.Wahr(x.PauseBis >= 4 + 1 + regeln.Von(Bebenstaerke.Stark).PauseTage, $"danach ist Pause, bis Tag {x.PauseBis}"); }
            if (alles) continue;
            if (spieler) { if (x.Leiter == leute[0].Nummer) { gefragt++; Ist.Wahr(x.Bebenfrage is { Staerke: Bebenstaerke.Stark }, "der Spieler wird gefragt"); x.NachBeben(Bebenantwort.Absteigen); Ist.Wahr(x.Bebenfrage is null && (x.ZiehtAb || x.Stand != Expeditionsstand.Laeuft), "er lässt absteigen"); } } else { zahl++; if (x.ZiehtAb || x.Stand != Expeditionsstand.Laeuft) schluss++; }
            } finally { feld.SetValue(regeln, echt); }
        }
        Console.WriteLine($"       {zahl} Expeditionen, {schluss} brechen ab, {gefragt} mal wurde der Spieler gefragt, {weg} mal war ein Lager weg, {ruhen} mal ging es nach einer Pause weiter"); Ist.Wahr(weg >= 1 && ruhen >= 1, "Lager weg und Pause kamen vor"); Ist.Wahr(zahl >= 5 && schluss * 2 >= zahl, "die meisten brechen ab"); Ist.Wahr(gefragt >= 1, "der Spieler als Leiter entscheidet selbst");
    }
}
