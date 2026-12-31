using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.AndereTeams.TeamHilfe;

namespace MountainMaster.Tests.AndereTeams;

/// <summary>Mehrere Teams am selben Berg (S4.6, P116): gemeinsame Uhr, Engstellen, Steine und Lawinen von anderen, Hilfe, Spielstand.</summary>
public static class MehrereTeamsTests
{
    private static readonly DateOnly Juli = new(1966, 7, 1);

    [Pruefung]
    public static void Keiner_ist_den_anderen_voraus()
    {
        using var k = TeamHilfe.Kern(); var tag = GuterTag(k, Juli); var x = k.BeginneMitAnderen(tag, false); for (int i = 0; i < 6; i++) k.LegeTeamAn(Leute(k, 2, 5 + i % 4), new[] { Nordwand, Westflanke, Mittellegi }[i % 3], tag);
        int schritte = 0, falsch = 0; var frueh = DateTime.MinValue; Berggruppe? dran = null;
        void Naechster() { dran = null; foreach (var (_, g) in x.Unterwegs) if (dran is null || g.Jetzt < dran.Jetzt) dran = g; }
        x.NachSchritt = (_, g) => { schritte++; if (!ReferenceEquals(g, dran) && dran is not null && g.Leute.Count > 0) falsch++; Naechster(); }; Naechster(); Bis(k, Um(tag, 48));
        Console.WriteLine($"       {schritte} Schritte, {x.Gewartet} mal gewartet, {x.Vorgelassen} mal vorgelassen, {x.Getroffen} Begegnungen"); Ist.Wahr(schritte > 100, "es passiert etwas"); Ist.Gleich(0, falsch, "immer ist die früheste Uhr dran");
        Ist.Wahr(x.Unterwegs.All(u => u.Gruppe.Jetzt >= Um(tag, 48)), "und alle kommen am selben Zeitpunkt an");
    }

    [Pruefung]
    public static void An_der_Engstelle_wird_gewartet_und_vorgelassen()
    {
        using var k = TeamHilfe.Kern();
        (int Warten, int Vor, int Zugleich) Lauf(int stufeVorn, int stufeHinten, Zielart will, double spaeter)
        {
            int warten = 0, vor = 0, zugleich = 0;
            for (int i = 0; i < 12; i++)
            {
                k.Wuerfel.Seed($"engstelle|{i}"); k.BaueWelt(1966, 9 + i); var tag = GuterTag(k, Juli.AddDays(i)); var x = k.BeginneMitAnderen(tag, false); k.LegeTeamAn(Leute(k, 3, stufeVorn, Neutral), Mittellegi, tag, will: will, beginn: Um(tag, 3)); k.LegeTeamAn(Leute(k, 2, stufeHinten, Neutral), Mittellegi, tag, will: will, beginn: Um(tag, 3 + spaeter));
                // Wer wann an welcher Kletterstelle war, aus den Uhren vor und nach jedem Schritt
                var war = new List<(Team T, int Feld, DateTime Von, DateTime Bis)>(); var uhr = new Dictionary<Berggruppe, (DateTime Wann, Weg Weg, int Stelle)>(); bool zusammen = false;
                x.NachSchritt = (t, g) =>
                {
                    zusammen |= x.Zusammen.Count > 0; if (uhr.TryGetValue(g, out var v) && v.Stelle < v.Weg.Stellen.Count && v.Weg.Stellen[v.Stelle].Klettern && ReferenceEquals(v.Weg, g.Weg) && g.Stelle > v.Stelle && x.Vorgelassen == 0 && !zusammen && !g.Abwaerts) war.Add((t, v.Weg.Stellen[v.Stelle].FeldVon, v.Wann, g.Jetzt)); uhr[g] = (g.Jetzt, g.Weg, g.Stelle);
                };
                Bis(k, Um(tag, 30)); warten += x.Gewartet; vor += x.Vorgelassen; zugleich += war.Count(p => war.Any(q => q.T != p.T && q.Feld == p.Feld && p.Von < q.Von && q.Von.AddMinutes(3) < p.Bis)); k.BeendeMitAnderen();
            }
            return (warten, vor, zugleich);
        }
        var gleich = Lauf(7, 7, Zielart.Hinauf, .2); var schnell = Lauf(4, 8, Zielart.Hinauf, .5); var rivalen = Lauf(4, 8, Zielart.AlsErster, .5);          // seit Haken überall erlaubt sind, ist ein Team mit 5 am Grat kaum langsamer Console.WriteLine($"       gleich schnell {gleich}, hinten schneller {schnell}, Konkurrenten {rivalen}");
        Ist.Wahr(gleich.Warten > 0, "wer dahinter ist, wartet"); Ist.Wahr(schnell.Vor > 0, "wer viel schneller ist, wird vorgelassen"); Ist.Gleich(0, rivalen.Vor, "Konkurrenten lassen einander nicht vorbei"); Ist.Wahr(rivalen.Warten > schnell.Warten, "sie warten lieber"); Ist.Wahr(gleich.Zugleich + rivalen.Zugleich == 0, "nie zwei Teams zugleich an derselben Stelle");
    }

    [Pruefung]
    public static void Wer_ueber_ihnen_klettert_tritt_Steine_los()
    {
        int gesehen = 0; for (int i = 0; i < 4; i++)
        {
            using var k = TeamHilfe.Kern(1966, 9 + i); var tag = GuterTag(k, Juli); var t = Spieler(k, Nordwand, tag, 4); k.BeginneMitAnderen(tag, false); for (int j = 0; j < 3; j++) k.LegeTeamAn(Leute(k, 2, 7), Nordwand, tag, beginn: Um(tag, 3 + j * .3)); Bis(k, Um(tag, 24)); gesehen += t.Ereignisse.Count(e => e.Kennung == "berg.andere_ueber_ihnen");
            if (i == 0) Console.WriteLine("       " + string.Join(", ", t.Ereignisse.GroupBy(e => e.Kennung[5..]).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => $"{g.Key} {g.Count()}")));
        }
        Ist.Wahr(gesehen > 0, "der Spieler sieht sie über sich");
        // Mit jemandem darüber ist es doppelt so schlimm wie sonst, für jedes Team gleich
        using var m = TeamHilfe.Kern(); var tg = GuterTag(m, Juli); var g = m.Gelaende!; var u = m.Unterwegs; var weg = Weg.Auf(g, g.Route(Nordwand)!, u.Regeln, false, m.Welt!.Jahr.Steht); var felder = weg.Stellen.SelectMany(s => s.Glieder).Select(z => z.Feld).Where(f => g.Stein[f] > 0).ToArray(); var oben = Leute(m, 1, 7)[0]; var unten = Leute(m, 1, 7)[0]; int f1 = -1;
        foreach (int f in felder) { u.Gefahren.Kletternde.Klettert(new[] { m.Mitglied(oben, new Ausstattung()).Geher }, felder.Where(z => g.Z[z] > g.Z[f]).ToArray(), tg, 10, 1); if (u.Gefahren.Kletternde.Ueber(f, tg, 10.5, new[] { unten })) { f1 = f; break; } }
        Ist.Wahr(f1 >= 0, "es gibt eine Stelle in der Falllinie"); Ist.Wahr(!u.Gefahren.Kletternde.Ueber(f1, tg, 10.5, new[] { oben }), "wer selbst dort klettert, zählt nicht"); Ist.Wahr(!u.Gefahren.Kletternde.Ueber(f1, tg, 11.5, new[] { unten }), "ist er weg, ist es vorbei");
    }

    [Pruefung]
    public static void Eine_losgetretene_Lawine_trifft_auch_andere()
    {
        using var k = TeamHilfe.Kern(1966, 9); var tag = GuterTag(k, Juli); var x = k.BeginneMitAnderen(tag, false); var a = k.LegeTeamAn(Leute(k, 2, 7), Westflanke, tag); var b = k.LegeTeamAn(Leute(k, 2, 7), Nordwand, tag); var g = k.Gelaende!; var u = k.Unterwegs; var gr = a.Tour!.Gruppen[0];
        // Ein Hang, der die Gruppe an ihrer Stelle erreicht
        Losgetreten? l = null; Bis(k, Um(tag, 20), () => { int f = gr.Feld; if (g.LawinenHang[f] != 0) l = new(new[] { b.Leute.First().Nummer }, g.LawinenHang[f], (Lawinenstufe)2, f, tag, gr.Jetzt.TimeOfDay.TotalHours); return l is not null || !a.AmBerg; });
        Ist.Wahr(l is not null, "sie queren einen Hang"); var vorher = gr.Jetzt; u.Losgetreten!.Invoke(l!); Ist.Gleich(1, x.VonAnderenGetroffen, "die darunter trifft es, die an der Nordwand nicht"); Ist.Wahr(gr.Jetzt > vorher || a.Leute.Any(m => !m.Lebt) || a.Tour.Verlauf.Vorfaelle.Count > 0, "und es hat Folgen");
        // Was danach erzählt werden kann, steht im Verlauf und bleibt nach dem Laden gleich (LAWINEN L5 Punkt 8)
        var la = a.Tour.Verlauf.Lawinen.Single(); Ist.Gleich(Lawinenstufe.Gross, la.Was.Stufe, "wie groß sie war"); Ist.Gleich(l!.Hang, la.Was.Hang, "von welchem Hang"); Ist.Gleich(-1, la.Was.Ausgeloest, "keiner von ihnen hat sie ausgelöst"); Ist.Wahr(la.Was.Erfasst.Length > 0 && la.Was.Erfasst.Concat(la.Was.Daneben).Order().SequenceEqual(a.Leute.Select(m => m.Nummer).Order()), "jeder war entweder darin oder daneben");
        string Text(Kern.Leiten.Tourverlauf v) => System.Text.Json.JsonSerializer.Serialize(v.Lawinen); Ist.Gleich(Text(a.Tour.Verlauf), Text(Kern.Leiten.Tourverlauf.Laden(a.Tour.Verlauf.Speichern())), "nach dem Laden dasselbe");
        u.Losgetreten!.Invoke(l! with { Wer = new[] { a.Leute.First().Nummer } }); Ist.Gleich(1, x.VonAnderenGetroffen, "wer sie selbst löst, ist hier nicht gemeint, den trifft sie schon in der eigenen Rechnung");
    }

    private sealed class Danach(Action was) : IDisposable { public void Dispose() => was(); }
    /// <summary>Wer wegen eines Hangs lieber gewartet hätte, steht hinterher als Warner da, aber nur, wenn doch gegangen wurde (LAWINEN L5 Punkt 8).</summary>
    [Pruefung]
    public static void Wer_vor_dem_Hang_warnte_steht_im_Verlauf()
    {
        int gewarnt = 0, beratungen = 0, geladen = 0;
        for (int i = 0; i < 12 && (gewarnt < 3 || geladen < 1); i++)
        {
            // Mit Hängen, die leicht abgehen, sonst wäre man sich fast immer einig
            using var k = TeamHilfe.Kern(1966, 9 + i); var loest = (double[])typeof(Kern.Gefahren.Gefahrenregeln).GetField("_loest", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(k.Unterwegs.Gefahren.R)!; var echt = loest.ToArray(); Array.Fill(loest, .001 + .001 * (i % 6)); using var zurueck = new Danach(() => echt.CopyTo(loest, 0));
            var tag = new DateOnly(1966, 1, 5).AddDays(i * 2); k.BeginneMitAnderen(tag, false); var leute = Leute(k, 1, 8, "RECKLESS").Concat(Leute(k, 1, 8, "CAUTIOUS")).ToArray(); var t = k.LegeTeamAn(leute, Westflanke, tag, beginn: Um(tag, 7)); var tour = t.Tour!;
            tour.Nachgesehen = b =>
            {
                beratungen++; var plan = b.Beschluss.Plan; foreach (int nr in b.Gruppe.Gewarnt)
                {
                    int wer = Enumerable.Range(0, b.Leute.Count).Single(x => b.Leute[x].Nummer == nr); gewarnt++;
                    Ist.Wahr(b.Moeglich[wer][b.Beschluss.Wuensche[wer].Nr].Art is Was.Umkehren or Was.Warten or Was.Biwak or Was.Pause, "wer warnte, wollte nicht weiter"); Ist.Wahr(b.Moeglich[wer][plan].Art is not (Was.Umkehren or Was.Warten or Was.Biwak or Was.Pause), "und es ging doch weiter");
                }
            };
            Bis(k, Um(tag, 23), () => { if (tour.Gruppen.Count == 0 || tour.Gruppen[0].Gewarnt.Length == 0 || geladen > 0) return !t.AmBerg; geladen++; Ist.Wahr(tour.Speichern().ToJsonString().Contains("\"gewarnt\":[" + string.Join(",", tour.Gruppen[0].Gewarnt) + "]"), "steht im Spielstand"); return false; }); k.BeendeMitAnderen();
        }
        Console.WriteLine($"       {beratungen} Beratungen, {gewarnt} mal gewarnt"); Ist.Wahr(gewarnt > 0 && geladen > 0, "manchmal warnt einer");
    }

    [Pruefung]
    public static void Hobbygruppen_kommen_klettern_und_gehen_wieder()
    {
        using var k = TeamHilfe.Kern(1990); int vorher = k.Kartei.Anzahl; var x = k.BeginneMitAnderen(new DateOnly(1990, 7, 1)); var alle = new HashSet<Team>(); var zahl = new List<int>(); for (int d = 0; d < 6; d++) { foreach (var t in x.Teams) if (alle.Add(t)) zahl.Add(t.Leute.Count()); Bis(k, Um(x.Heute, 24)); k.NeuerTagAmBerg(x.Heute.AddDays(1)); }
        int teams = alle.Count, los = alle.Count(t => t.Tour!.Verlauf.Stuecke.Count > 0); Console.WriteLine($"       sechs Tage im Juli 1990: {teams} Gruppen, {los} sind losgegangen, {x.Getroffen} Begegnungen, {x.Teams.Count} noch da"); Ist.Wahr(teams > 10 && los > 5, "es ist etwas los"); Ist.Wahr(alle.All(t => t.Art == Teamart.Hobby) && zahl.All(n => n is >= 1 and <= 5), "eins bis fünf Leute gehen los, unterwegs können Helfer dazukommen");
        Ist.Wahr(x.Teams.All(t => t.AmBerg), "wer fertig ist, ist weg"); int tote = alle.Sum(t => t.Leute.Count(l => !l.Lebt)); k.BeendeMitAnderen(); Ist.Gleich(vorher + tote, k.Kartei.Anzahl, "wer unten ist, wird nicht gespeichert, nur wer am Berg geblieben ist, behält seinen Namen");
    }

    [Pruefung]
    public static void In_der_vollen_Huette_bleibt_der_Boden()
    {
        using var k = TeamHilfe.Kern(1990); var g = k.Gelaende!; bool Huette(int f) => g.OrteAmFeld(f).Any(o => g.Orte[o].Art == "huette" && k.Welt!.Jahr.Steht(o)); var r = g.Routen.First(z => z.Felder.Length > 12 && z.Felder[..^10].Any(Huette)); int ab = Array.FindIndex(r.Felder, Huette); var ziel = r.Felder[ab];
        var linie = MountainMaster.Kern.Linien.Linie.Neu(g, "linie|ab_huette", MountainMaster.Kern.Linien.Linienart.Gezeichnet, r.Felder[ab..]); var tag = new DateOnly(1990, 7, 10); k.BeginneMitAnderen(tag, false); var teams = Enumerable.Range(0, 11).Select(i => k.LegeTeamAn(Leute(k, 4, 6, Neutral), linie, r.Ziel, tag, beginn: Um(tag, 14 + i * .1))).ToArray();
        Platzart Platz(Team t) => k.Vorausschau.Nachtlager(t.Leute.ToArray(), ziel, false, Um(tag, 22)).Plaetze[0].Art; Ist.Wahr(teams.All(t => t.Tour!.Gruppen[0].Feld == ziel), "alle sind in der Hütte"); Ist.Wahr(teams[..10].All(t => Platz(t) == Platzart.Huette), "vierzig haben ein Bett"); Ist.Gleich(Platzart.Basislager, Platz(teams[10]), "wer zuletzt kommt, erholt sich auf dem Boden nur wie im Zelt"); k.BeendeMitAnderen(); Ist.Wahr(k.Vorausschau.HuetteVoll is null, "ohne die anderen ist immer Platz");
    }

    [Pruefung]
    public static void Schnell_genug_und_ohne_Dateien()
    {
        using var k = TeamHilfe.Kern(); var tag = GuterTag(k, Juli);
        double Tag(int teams) { k.BeendeTour(); var x = k.BeginneMitAnderen(tag, false); for (int i = 0; i < teams; i++) k.LegeTeamAn(Leute(k, 2, 5 + i % 4), new[] { Nordwand, Westflanke, Mittellegi }[i % 3], tag, beginn: Um(tag, 3 + i % 6 * .5)); var uhr = Stopwatch.StartNew(); Bis(k, Um(tag, 24)); double s = uhr.Elapsed.TotalSeconds; Console.WriteLine($"       {teams * 2} Leute {s:0.00} s, {x.Umwegsuchen} Umwege gesucht, {x.Getroffen} Begegnungen, {x.Gewartet} mal gewartet, {x.Zusammen.Count} mal zusammen, {x.Geholfen} mal geholfen"); k.BeendeMitAnderen(); return s; }
        Tag(3); long gelesen = Dateizugriff.Gelesen, geschrieben = Dateizugriff.Geschrieben; double a = Tag(10), b = Math.Min(Tag(50), Tag(50)); Ist.Gleich(gelesen, Dateizugriff.Gelesen, "keine Datei gelesen"); Ist.Gleich(geschrieben, Dateizugriff.Geschrieben, "keine Datei geschrieben");
        Ist.Wahr(b < 3, $"100 Leute unter 3 s ({b:0.0})"); Ist.Wahr(b < a * 5 * 2 + .3, "die Zeit wächst nur mit der Zahl der Leute");
    }
}
