using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Karriere.Fern;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Eichen;

/// <summary>
/// Rechnet auf den Etappenblättern viele Touren und nennt je Tour genau eine Ursache, warum niemand oben war, und je Toten, woran, wohin und auf welchem Stück (EICHEN-B, Teil 1). Befehl: berge.
/// </summary>
public static class Bergmessung
{
    public sealed record Toter(string Woran, bool Hinunter, string Wo, bool Hochtraeger, string Wann = "", int Etappe = 0);
    private static readonly string[] Wege = { "Absturz", "Steinschlag", "Eis", "Lawine", "Spalte", "Blitz" };
    /// <summary>ORTE=1: Tote nach Höhe und Ursache, Gipfel und nicht zurück je Charakter (EICHEN-J Punkte 9 und 10).</summary>
    public static readonly bool Orte = Environment.GetEnvironmentVariable("ORTE") is not null;
    public sealed class Tour { public string Gelaende = ""; public int Gruppe; public int Not, Gerettet, Gesucht, Einsaetze; public int[] Wege = new int[3]; public int SteheTag, Dauer; public List<double> BisSicher = new(); public Traegerschaft Wem; public int Leute, LeuteOben, Traeger, Ohne, ObenOhne; public bool Oben, Los, Exp, Flaschen; public Dictionary<(string, int), double> Orte = new(); public List<(string Wesen, int Stufe, bool Oben, bool Tot, bool Spaeter)> Personen = new(); public double Auf, Ganz; public string Ursache = "", Genau = ""; public List<Toter> Tote = new(); public List<(DateTime Wann, double Stunden, int Naechte)> Geschaetzt = new(); public List<(double Sagt, double Ist, int Geschaetzt, int Gebraucht)> Naechte = new(); public int[] Koennen = Array.Empty<int>(); public int Schwer, ErsterTag; public string Grund = ""; public int Versuche, Nr; public double[] Lager = Array.Empty<double>(); public string Chef = ""; public DateOnly Tag; public double[] Gaenge = new double[2]; public Dictionary<string, int> Hin = new(); public Dictionary<string, int> Tage = new(); }

    private static T Ruf<T>(object o, string name, params object?[] a) => (T)o.GetType().GetMethods((System.Reflection.BindingFlags)(-1)).First(m => m.Name == name && m.GetParameters().Length == a.Length).Invoke(o, a)!;

    // ---- Leute ------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Leute mit gewürfeltem Charakter wie im Spiel. Jede Fähigkeit liegt um die Stufe, die Hälfte genau darauf, sonst einen Punkt daneben. Was der Schwerpunkt nicht braucht, ist einen Punkt schwächer.</summary>
    /// <summary>
    /// Zum Trennen von Regel und Karte: Die Umgebungsvariable KARTE begrenzt nur im Speicher Werte auf den Feldern dieser Route, zum Beispiel „Fels:7800-8080:2;Stein:5200-6000:0.12“. An der Karte selbst ändert das nichts.
    /// </summary>
    private static readonly object Probe = new();
    internal static void Probekarte(MountainMaster.Kern.Welt.Gelaende g, string route)
    {
        if (Environment.GetEnvironmentVariable("KARTE") is not { Length: > 0 } was) return;
        foreach (string x in was.Split(';'))
        {
            var t = x.Split(':'); var h = t[1].Split('-').Select(int.Parse).ToArray(); double w = double.Parse(t[2], System.Globalization.CultureInfo.InvariantCulture);
            foreach (int f in g.Route(route)!.Felder) if (g.Z[f] >= h[0] && g.Z[f] <= h[1])
                switch (t[0]) { case "Fels": g.Fels[f] = Math.Min(g.Fels[f], (byte)w); break; case "Eis": g.Eis[f] = Math.Min(g.Eis[f], (byte)w); break; case "Eis+": g.Eis[f] = Math.Max(g.Eis[f], (byte)w); break; case "Fels+": g.Fels[f] = Math.Max(g.Fels[f], (byte)w); break; case "Serac+": g.Serac[f] = Math.Max(g.Serac[f], (float)w); break; case "Stein": g.Stein[f] = Math.Min(g.Stein[f], (float)w); break; case "Serac": g.Serac[f] = Math.Min(g.Serac[f], (float)w); break; case "Steil": g.Steil[f] = Math.Min(g.Steil[f], (byte)w); break; }
        }
    }
    /// <summary>Für die Liste der Kartenfehler: welche Felder der Route in dieser Höhe mehr haben als das. FELDER="Stein:3400-3800:0.1".</summary>
    internal static void FelderZeigen(MountainMaster.Kern.Welt.Gelaende g, string route, TextWriter aus)
    {
        if (Environment.GetEnvironmentVariable("FELDER") is not { Length: > 0 } was) return;
        foreach (string x in was.Split(';'))
        {
            var t = x.Split(':'); var h = t[1].Split('-').Select(int.Parse).ToArray(); double ab = double.Parse(t[2], System.Globalization.CultureInfo.InvariantCulture); double W(int f) => t[0] switch { "Fels" => g.Fels[f], "Eis" => g.Eis[f], "Steil" => g.Steil[f], "Serac" => g.Serac[f], _ => g.Stein[f] };
            var da = g.Route(route)!.Felder.Distinct().Where(f => g.Z[f] >= h[0] && g.Z[f] <= h[1]).ToArray(); var zu = da.Where(f => W(f) > ab).ToArray(); if (zu.Length == 0) { aus.WriteLine($"FELDER {x}: keins von {da.Length}"); continue; }
            aus.WriteLine($"FELDER {x}: {zu.Length} von {da.Length}, {zu.Min(f => g.Z[f]):0} bis {zu.Max(f => g.Z[f]):0} m, Wert {zu.Min(W):0.##} bis {zu.Max(W):0.##}: {string.Join(" ", zu.OrderByDescending(W).Take(6).Select(f => $"{f}"))}");
        }
    }
    /// <summary>Wie viele in Not kamen, wie viele heil geholt wurden, gesucht wurde und wie lange es dauerte (RETTUNG).</summary>
    private static void Rettung(Tour a, IEnumerable<Kern.Entscheiden.Bergereignis> ereignisse, Spielkern k)
    {
        var seit = new Dictionary<int, DateTime>(); foreach (var e in ereignisse.OrderBy(e => e.Tag).ThenBy(e => e.Uhr))
        {
            var um = e.Tag.ToDateTime(TimeOnly.MinValue).AddHours(e.Uhr); int wer = e.Beteiligte.Count > 0 ? e.Beteiligte[0] : 0;
            if (e.Kennung == "berg.braucht_hilfe") { a.Not++; seit.TryAdd(wer, um); } else if (e.Kennung == "berg.vermisst") a.Gesucht++; else if (e.Kennung == "berg.gerettet") { a.Gerettet++; if (seit.Remove(wer, out var ab)) a.BisSicher.Add((um - ab).TotalHours); }
        }
        a.Einsaetze += k.Einsaetze.Count; k.Einsaetze.Clear();
    }

    public static Kletterer[] Leute(Spielkern haupt, Schwerpunkt wer, int[] stufen, int nr, Zufall w, int jahr)
    {
        var l = new Kletterer[stufen.Length]; lock (haupt) { var kartei = new Kartei(); for (int i = 0; i < l.Length; i++) l[i] = NeuerKletterer.AusVorlage(haupt.Anlage, kartei, w, new Vorlage(wer, (Vorlagenstufe)Math.Clamp(stufen[i], 4, 8)), jahr, wieAndere: true).Fertig(kartei, w); }
        for (int i = 0; i < l.Length; i++) { Koennen(l[i], wer, stufen[i], w); l[i].Nummer = 1_000_000 + nr % 100_000 * 10 + i; } return l;
    }
    private static void Koennen(Kletterer k, Schwerpunkt wer, int stufe, Zufall w)
    {
        for (int f = 0; f < 10; f++) { var x = (Faehigkeit)f; int ab = wer == Schwerpunkt.FelsBigWall && x is Faehigkeit.Eis or Faehigkeit.Hoehe && wer is not (Schwerpunkt.Hoehe or Schwerpunkt.Allrounder) ? 1 : 0; double u = w.Random(); k[x] = Math.Clamp(stufe - ab + (u < .25 ? -1 : u < .5 ? 1 : 0), 1, 10); }
    }

    private static void Praege(Spielkern haupt, Messberg b, Kletterer[] leute)
    {
        var alle = haupt.Anlage.Eigenschaften;
        foreach (var k in leute)
        {
            if (b.Risiko > 0) k[Faehigkeit.Risiko] = b.Risiko;
            if (b.Art is null) continue;
            foreach (string c in new[] { "RECKLESS", "CAUTIOUS", "FEARLESS", "NERVOUS" }) if (alle.Finde(c) is { } e) k.Eigenschaften.Remove((byte)e.Nr);
            if (b.Art != "gewoehnlich") k.Eigenschaften.Add((byte)alle.Finde(b.Art == "waghalsig" ? "RECKLESS" : "CAUTIOUS")!.Nr);
        }
    }

    // ---- Umkehren oder weiter (FIX-13, Fund 49) ----------------------------------------------------------------------------------------------------------

    /// <summary>Je Viertel des Wegs hinauf: Kehren sie dort um oder gehen sie weiter, und wie viele sterben danach.</summary>
    private static List<(string Art, int Viertel, bool Um, int Lebten, int Tot)>? Rueckzuege;
    public static void Rueckzug(string nur, int zahl, TextWriter aus)
    {
        using var haupt = Haupt();
        foreach (string name in nur.Split(',')) foreach (string art in new[] { "waghalsig", "gewoehnlich", "vorsichtig" })
        {
            Rueckzuege = new(); Miss(haupt, Messberge.Alle(name).First() with { Teams = new[] { new Mischteam(1, new[] { 7, 7 }) }, Art = art }, zahl);
            foreach (var v in Rueckzuege.GroupBy(r => r.Viertel).OrderBy(v => v.Key)) { string Teil(bool um) { var l = v.Where(r => r.Um == um).ToArray(); int n = l.Sum(r => r.Lebten), t = l.Sum(r => r.Tot); return $"{n,6} Leute, tot {100.0 * t / Math.Max(1, n):0.00} +/- {100 * Math.Sqrt(Math.Max(1, t)) / Math.Max(1, n):0.00}"; } aus.WriteLine($"RUECKZUG {name} {art,-12} Viertel {v.Key + 1}: kehrt um {Teil(true)} | weiter {Teil(false)}"); }
            aus.Flush(); Rueckzuege = null; GC.Collect();
        }
    }

    // ---- Tafeln nach Können und Charakter (EICHEN-D, Punkt 18) ----------------------------------------------------------------------------------------

    private static readonly string[] TafelBerge = { "nanga", "annapurna", "manaslu", "lhotse", "k2", "everest", "nordwand7", "westflanke", "nose" };
    public static void Tafel(string nur, int zahl, string welche, TextWriter aus)
    {
        using var haupt = Haupt();
        foreach (string name in nur.Length > 0 ? nur.Split(',') : TafelBerge)
        {
            var b = Messberge.Alle(name).First(); bool exp = b.Expedition is not null; var varianten = new List<(string Wie, Messberg B)>();
            Messberg Mit(params int[] k) => b with { Teams = new[] { new Mischteam(1, exp && k.Length == 2 && k[0] == k[1] ? new[] { k[0] } : k) } };
            if (welche == "gemischt") foreach (var (k, r) in new[] { (9, 4), (9, 9), (5, 4), (5, 9) }) varianten.Add(($"K {k} Blick {r}", Mit(k, k) with { Art = "gewoehnlich", Risiko = r }));          // Kletterkönnen und Gefahrenblick getrennt, EICHEN-I Punkt 9
            else if (welche != "art")
            {
                foreach (int k in name is "nordwand7" ? new[] { 4, 5, 6, 7, 8, 9, 10 } : name is "westflanke" or "nose" ? new[] { 4, 5, 6, 8, 10 } : new[] { 4, 6, 8, 10 }) varianten.Add(($"Koennen {k}", Mit(k, k) with { Art = "gewoehnlich" }));
                if (name is "nanga" or "k2") varianten.Add(("Zwei 9+10 allein", Mit(9, 10) with { Expedition = new[] { (2, 0) } }));
            }
            if (welche is not ("koennen" or "gemischt"))
            {
                var sieben = Mit(7, 7);
                foreach (string a in new[] { "waghalsig", "gewoehnlich", "vorsichtig" }) varianten.Add((a, sieben with { Art = a }));
                foreach (int r in new[] { 4, 9 }) varianten.Add(($"Gefahr {r}", sieben with { Art = "gewoehnlich", Risiko = r }));
            }
            foreach (var (wie, v) in varianten)
            {
                var uhr = Stopwatch.StartNew(); var l = Miss(haupt, v, zahl); var los = l.Where(t => t.Los).ToArray(); int leute = los.Sum(t => t.Leute), alle = los.Sum(t => t.Leute + t.Traeger); var tote = los.SelectMany(t => t.Tote).ToArray();
                double Je(string u) => tote.Count(t => t.Woran == u) * 100.0 / Math.Max(1, alle);
                aus.WriteLine($"TAFEL {name,-10} {wie,-16} los {100.0 * los.Length / l.Length,3:0} oben {100.0 * los.Count(t => t.Oben) / Math.Max(1, los.Length),3:0} leute {100.0 * los.Sum(t => t.LeuteOben) / Math.Max(1, leute),3:0} tote {tote.Length * 100.0 / Math.Max(1, alle),6:0.00}  | {Reihe(tote.Select(t => t.Woran), 3)} | {Reihe(los.Where(t => !t.Oben).Select(t => t.Exp ? t.Grund : t.Ursache), 3)} | Lawine {Je("Lawine"):0.00} Spalte {Je("Spalte"):0.00} Kälte/Blitz {Je("Kälte") + Je("Blitz"):0.00} | {uhr.Elapsed.TotalSeconds:0} s"); aus.Flush(); GC.Collect();
            }
        }
    }

    // ---- Touren -----------------------------------------------------------------------------------------------------------------------------------

    private static string Woran(Todesursache u) => u switch { Todesursache.Sturz => "Absturz", Todesursache.Eisschlag => "Eis", Todesursache.Kaelte => "Kälte", Todesursache.Oedem => "Höhe", _ => u.ToString() };

    private static Tour Eine(Spielkern haupt, Spielkern k, Messberg b, string route, int nr, TextWriter? spur = null)
    {
        var w = new Zufall($"berge|{b.Name}|{nr}"); double x = w.Random() * b.Teams.Sum(t => t.Anteil); int i = 0; while (i < b.Teams.Length - 1 && (x -= b.Teams[i].Anteil) >= 0) i++; var stufen = Environment.GetEnvironmentVariable("SPURK") is { } sk ? sk.Split('/').Select(int.Parse).ToArray() : b.Teams[i].Koennen;          // SPURK=6: nur dieses Können, für bergspur
        var leute = Leute(haupt, b.Wer, stufen, nr, w, b.Jahr); Praege(haupt, b, leute); var r = k.Gelaende!.Route(route)!; var welt = k.Welt!; int bis = b.Monate.Bis < b.Monate.Von ? b.Monate.Bis + 12 : b.Monate.Bis; var von = new DateOnly(b.Jahr, b.Monate.Von, 1); int saison = von.AddMonths(bis - b.Monate.Von + 1).DayNumber - von.DayNumber; var tag = von.AddDays((int)w.RandRange(saison));
        // Losgegangen wird wie bei jeder fernen Tour: Für die Tage der Tour ist kein schlechtes Wetter angesagt, so weit der Bericht reicht
        var (auf, ab) = Ruf<ValueTuple<Weg, Weg>>(k, "Wege", r); double plan = (auf.Stellen.Sum(s => s.Minuten) + ab.Stellen.Sum(s => s.Minuten)) / 60; double risiko = leute.Max(l => l[Faehigkeit.Risiko]); var quelle = welt.Vorhersage.Ausruestung(leute.Length, leute.Any(l => MountainMaster.Kern.Entscheiden.Wesenszuege.Von(l, k.Eigenschaften).Hat(Wesen.Vorsichtig)), plan); int tage = Math.Min(Math.Max(1, (int)Math.Ceiling(plan / 9)), Math.Max(1, welt.Vorhersage.Reichweite(welt.Zone, tag.Year, quelle, risiko)));
        for (int t = 0; t < 60 && welt.VorhersageFuerGipfel(r.Felder[^1], tag, tage, tage / 2, quelle, risiko).Any(p => p != Phase.Gut); t++) { tag = tag.AddDays(1); if (tag.DayNumber - von.DayNumber >= saison) tag = von; }          // nach der Saison geht keiner mehr
        typeof(Spielkern).GetMethod("Frisch", (System.Reflection.BindingFlags)(-1))!.Invoke(k, null); var tour = Vergleich.BeginneFern(k, leute, r, tag, b.Gewicht, w); var a = new Tour { Leute = leute.Length, Koennen = stufen }; var alle = tour.Gruppen[0].Leute.ToArray(); var g = k.Gelaende!; if (OhneTeil.Length > 0) { foreach (var q in alle) q.Geher.Ausstattung[OhneTeil] = null; tour.V.Vergiss(); }
        double wand = 0; int viertel = 0; bool um0 = false; var lebten = new int[5];
        int gemeldet = 0; void Melde() { if (spur is null) return; for (; gemeldet < tour.Ereignisse.Count; gemeldet++) { var e = tour.Ereignisse[gemeldet]; spur.WriteLine($"  * {e.Tag:dd.MM.} {e.Uhr,5:0.0} {g.Z[e.Feld],5:0} m {e.Kennung} {string.Join(" ", e.Werte)}"); } }
        spur?.WriteLine($"{b.Name} Nr {nr}, Können {string.Join("/", stufen)}, los {tag:dd.MM.yyyy}, Plan hinauf {auf.Stellen.Sum(s => s.Minuten) / 60:0.0} h, hinunter {ab.Stellen.Sum(s => s.Minuten) / 60:0.0} h, Rationen {alle[0].Rationen}");
        if (spur is not null) FelderZeigen(g, route, spur);
        if (spur is not null && Environment.GetEnvironmentVariable("STELLEN") is not null) foreach (bool runter in new[] { false, true })
        {
            var wann = tag.ToDateTime(new TimeOnly(6, 0)); var weg = runter ? ab : auf; for (int s0 = 0; s0 < weg.Stellen.Count; s0++) { var st = weg.Stellen[s0]; var bl = tour.V.Stelle(alle, st, Technik.Ueblich, wann, runter); var f0 = st.Glieder.MaxBy(q => Math.Max(g.Fels[q.Feld], g.Eis[q.Feld]))!.Feld; spur.WriteLine($"   {(runter ? "ab" : "auf")} {s0} {g.Z[st.FeldVon]:0}-{g.Z[st.FeldBis]:0} m {st.LaengeM:0} m Wert {st.Wert} Fels {g.Fels[f0]} Eis {g.Eis[f0]} steil {g.Steil[f0]} {g.Bausteine[g.Baustein[f0]]}: " + (bl is null ? "geht nicht" : $"{(bl.Abseilen ? "abseilen" : bl.Wie.AmFixseil ? "Fixseil" : bl.Wie.Seil.ToString())} {bl.Stunden:0.0} h Sturz {bl.Sturz * 100:0.000} schlimm {bl.Schlimm.Max() * 100:0.000} tot {bl.Droht.Tot * 100:0.000} Stein {bl.Droht.Stein * 100:0.000} Summe {bl.Summe[0]:0.0}")); if (bl is not null) wann = wann.AddHours(bl.Stunden); }
        }
        (string, string)? um = null; tour.Nachgesehen = be => { if (!be.Gruppe.Abwaerts && !tour.Verlauf.Expedition && be.Moeglich[0].FirstOrDefault(m => m.ZumZiel && m.Art is Was.Weiter or Was.Haken or Was.Schnell) is { Stunden: > 0 } sch) a.Geschaetzt.Add((be.Gruppe.Jetzt, sch.Stunden, sch.Naechte)); if (spur is not null) { Melde(); var q = be.Gruppe; spur.WriteLine($"{q.Jetzt:dd.MM. HH:mm} {g.Z[q.Feld],5:0} m {(q.Abwaerts ? "ab" : "auf")} {q.Stelle}/{q.Weg.Stellen.Count} {be.Lage} => {be.Moeglich[0][be.Beschluss.Plan].Art} | {string.Join(" | ", be.Leute.Select((x, i) => $"Grenze {be.Grenzen[i]:0} En {x.Energie:0} {string.Join(", ", be.Moeglich[i].Select(m => $"{m.Art} {tour.E.Gefahr(x, m, be.Leute):0} ({m.Chance * 100:0.0}% {m.Stunden:0.0}h W{m.Wetter} S{m.Summe:0.0} R{m.Rueckweg:0.0}{(m.Nacht ? " Nacht" : "")}{(m.VorratKnapp ? " knapp" : "")})"))}").Take(1))}"); } if (um is null && !be.Gruppe.Abwaerts && be.Moeglich[0][be.Beschluss.Plan].Art == Was.Umkehren) um = Grund(tour, be); }; var tot = new HashSet<int>();
        while (true)
        {
            bool weiter = tour.Schritt(); Melde();
            if (Rueckzuege is not null && tour.Gruppen[0] is { } r0 && !r0.WarOben) { double an = r0.Abwaerts ? wand : r0.Stelle / (double)r0.Weg.Stellen.Count; if (!r0.Abwaerts) wand = Math.Max(wand, an); while (viertel < 4 && wand >= viertel / 4.0) { lebten[viertel++] = alle.Count(l => l.Lebt); } if (r0.Abwaerts && !um0) { um0 = true; lebten[4] = alle.Count(l => l.Lebt); } }
            if (spur is not null && Environment.GetEnvironmentVariable("KRAFT") is not null && !tour.Gruppen[0].Abwaerts) { var q = tour.Gruppen[0]; var pl = q.GetType().GetProperty("PlanAuf", (BindingFlags)(-1))?.GetValue(q) ?? q.GetType().GetField("PlanAuf", (BindingFlags)(-1))!.GetValue(q)!; spur.WriteLine($"    {q.Jetzt:dd. HH:mm} Stelle {q.Stelle}, Energie {string.Join("/", alle.Select(l => $"{l.Koerper.Energie:0}"))}, Plan noch {string.Join("/", alle.Select(l => $"{Ruf<double>(pl, "Energie", l.Nummer, q.Stelle, q.Weg.Stellen.Count):0}"))}, {((double[])pl.GetType().GetProperty("StundenAb")!.GetValue(pl)!)[q.Stelle]:0.0} h"); }
            foreach (var l in alle) if (!l.Lebt && tot.Add(l.Nummer)) { var gr = tour.Gruppen.First(q => q.Leute.Contains(l)); int f = Math.Min(gr.Feld, g.N - 1); a.Tote.Add(new(Woran(l.Koerper.Ursache), gr.Abwaerts, $"{g.Z[f] / 100:0}00 m {g.Bausteine[g.Baustein[f]]}", false)); Ort(a, Woran(l.Koerper.Ursache), g.Z[f], 1); Wer(a, l, a.Koennen.Max(), gr.WarOben, gr.Abwaerts); }
            if (!weiter) break;
        }
        if (Rueckzuege is { } rz) { int leben = alle.Count(l => l.Lebt); lock (rz) for (int v = 0; v < viertel; v++) rz.Add((b.Art ?? "", v, um0 && v == viertel - 1, um0 && v == viertel - 1 ? lebten[4] : lebten[v], (um0 && v == viertel - 1 ? lebten[4] : lebten[v]) - leben)); }
        Rettung(a, tour.Ereignisse, k); a.LeuteOben = tour.Gruppen.Where(q => q.WarOben).Sum(q => q.Leute.Count); a.Oben = a.LeuteOben > 0; a.Ganz = (tour.Gruppen.Max(q => q.Jetzt) - tour.Gruppen[0].Beginn).TotalHours; a.Los = a.Ganz > .01; a.Schwer = tour.Verlauf.Vorfaelle.Count(v => v.Art is Vorfallart.Schwer or Vorfallart.SehrSchwer); if (tour.Gruppen.Min(q => q.ObenUm) is { } ob) a.Auf = (ob - tour.Gruppen[0].Beginn).TotalHours;
        if (tour.Gruppen.Min(q => q.ObenUm) is { } obenUm) foreach (var (wann, h, nn) in a.Geschaetzt.Where(q => q.Wann < obenUm)) a.Naechte.Add((h, (obenUm - wann).TotalHours, nn, tour.Verlauf.Rasten.Where(q => q.Biwak).Select(q => (Von: q.Von.ToDateTime(TimeOnly.MinValue).AddHours(q.VonUhr), Bis: q.Bis.ToDateTime(TimeOnly.MinValue).AddHours(q.BisUhr))).Where(q => q.Bis > q.Von.AddHours(1) && q.Bis > wann.AddHours(2) && q.Von < obenUm).Select(q => q.Von.AddHours(-12).Date).Distinct().Count()));
        if (!a.Oben) (a.Ursache, a.Genau) = !a.Los ? ("nicht los", um?.Item1 + ": " + um?.Item2) : um ?? (a.Tote.Count > 0 ? a.Tote[0].Woran : a.Schwer > 0 ? "Unfall" : g.Z[r.Felder[^1]] < 4000 ? "Zeit" : "Höhe", tour.Gruppen.Max(q => q.Stand).ToString()); Vergleich.BeendeFern(k, leute); foreach (var l in alle) if (l.Lebt) Wer(a, l, a.Koennen.Max(), tour.Gruppen.First(q => q.Leute.Contains(l)).WarOben, false); return a;
    }
    /// <summary>Die Expedition würfelt je Etappe, nicht je Feld. Der Ort eines Toten wird darum nach dem verteilt, was auf den Feldern seiner Etappe in seiner Richtung aus derselben Ursache droht.</summary>
    private static void Verorte(Tour a, Expeditionskarte karte, int letztes, DateOnly beginn, MountainMaster.Kern.Welt.Gelaende g)
    {
        var etappen = new Dictionary<(int, bool, int), Dictionary<int, double>>(); var alle = new Dictionary<int, List<(int Feld, bool Ab, double[] Teile)>>();
        for (int s = 0; s <= letztes; s++) { var liste = alle[s] = new(); karte.Sammle = (f, ab, teile) => liste.Add((f, ab, (double[])teile.Clone())); for (int t = 0; t < 4; t++) karte.Etappe(s, beginn.AddDays(400 + 10 * t), false); karte.Sammle = null; }
        foreach (var x in a.Tote)
        {
            int u = Array.IndexOf(Wege, x.Woran); var liste = alle[Math.Min(x.Etappe, letztes)]; var teil = liste.Where(q => u >= 0 ? q.Teile[u] > 0 : true).ToList(); if (teil.Any(q => q.Ab == x.Hinunter)) teil = teil.Where(q => q.Ab == x.Hinunter).ToList();
            double summe = teil.Sum(q => u >= 0 ? q.Teile[u] : 1); if (summe <= 0) { /* FIX-17: An der Messzeit war dort nichts zu stuerzen, am Unglueckstag schon (Schnee, Eis, Seil). Dann gilt die Mitte der Etappe, wie beim Toten im Spiel */ Ort(a, x.Woran, g.Z[karte.MitteDerEtappe(Math.Min(x.Etappe, letztes))], 1); continue; }
            foreach (var q in teil) Ort(a, x.Woran, g.Z[q.Feld], (u >= 0 ? q.Teile[u] : 1) / summe);
        }
    }
    private static void Ort(Tour a, string woran, double hoehe, double mal) { var key = (woran, (int)(hoehe / 250) * 250); a.Orte[key] = a.Orte.GetValueOrDefault(key) + mal; }
    private static void Wer(Tour a, Mitglied m, int stufe, bool oben, bool abwaerts)
    {
        var w = m.Wesen; var art = new List<string>(); if (w.HasFlag(Wesen.Waghalsig)) art.Add("waghalsig"); if (w.HasFlag(Wesen.Stur)) art.Add("stur"); if (w.HasFlag(Wesen.Ehrgeizig)) art.Add("ehrgeizig"); if (w.HasFlag(Wesen.Vorsichtig)) art.Add("vorsichtig"); if (art.Count == 0) art.Add("gewöhnlich");
        foreach (string x in art) a.Personen.Add((x, stufe, oben, !m.Lebt, !m.Lebt && (oben || abwaerts)));
    }

    /// <summary>Was ihnen an der besten Möglichkeit, die noch zum Ziel geführt hätte, am meisten Sorgen macht.</summary>
    private static (string, string) Grund(Bergtour t, Beratung b)
    {
        var R = t.E.R; if (b.Lage == Lagenart.Umkehrzeit) return ("Zeit", "Umkehrzeit"); if (t.WeilSichWerWeigert) { }
        var hin = Enumerable.Range(0, b.Leute.Count).SelectMany(i => b.Moeglich[i].Where(m => m.ZumZiel && !m.Allein && m.Art is not (Was.Warten or Was.Biwak or Was.Pause)).Select(m => (m, i, G: t.E.Gefahr(b.Leute[i], m, b.Leute) - b.Grenzen[i]))).GroupBy(x => x.m.Art).Select(g => g.MaxBy(x => x.G)).OrderBy(x => x.G).ToArray();
        if (hin.Length == 0) return ("Können", "geht so nicht"); var (m, wer, _) = hin[0]; var p = b.Leute[wer]; var gr = b.Gruppe; double hoff = 1;
        if (m.Wetter is Bergwetter.Sturm or Bergwetter.Gewitter) return ("Wetter", m.Wetter.ToString()); if (m.Summe is double s0 && s0 <= -R.ZuSchwerAb) return ("Können", "viel zu schwer"); if (m.Rueckweg < R.RueckwegSicherNicht) return ("Kraft", "reicht nicht");
        var l = new List<(string, double)> { ("Können", (m.Summe is double s ? R.JePunktZuSchwer * Math.Max(0, -s) : 0) + R.JeFehlversuch * m.Fehlversuche), ("Wetter", hoff * R.Wetter(m.Wetter)), ("Kraft", R.Rueckweg(m.Rueckweg) + (R.Schlimmer(p.Energie, 100, 0) - 1) * 40 + (m.VorratKnapp ? R.VorratKnapp : 0)), ("Zeit", m.Nacht ? R.Nacht : 0), ("Kälte", R.Kaelte(Math.Max(p.Kalt, m.KaltDanach.Kalt)) + (m.KaltDanach.Erfroren > p.Verletzt ? R.Verletzung(m.KaltDanach.Erfroren) : 0)), ("Höhe", R.Hoehe(p.Hoehenkrank) + (b.Leute.Max(q => q.Hoehenkrank) > 0 ? b.Leute.Max(q => ReferenceEquals(q, p) ? 0 : R.Andere(q.WieSchlimm)) : 0)), ("Verletzt", R.Verletzung(p.Verletzt)), ("Vorsicht", R.Chance(m.Chance)) };
        var (was, punkte) = l.MaxBy(x => x.Item2); if (was != "Vorsicht") return (was, m.Wetter == Bergwetter.Gut ? "" : m.Wetter.ToString());
        // Woher die Gefahr kommt, aus den Stellen bis zum nächsten Platz
        Bedrohung d = default; var jetzt = gr.Jetzt; var seil = gr.Lebende.Take(3).ToArray(); for (int i = gr.Stelle, n = 0; i < gr.Weg.Stellen.Count && n < 80; i++, n++) { if (t.V.Stelle(seil, gr.Weg.Stellen[i], m.Art == Was.Haken ? Technik.Haken : Technik.Ueblich, jetzt, false, null, gr.Nachziehen, gr.Neuland) is not { } st) break; d = d.Dann(st.Droht); jetzt = jetzt.AddHours(st.Stunden); if (gr.Weg.Stellen[i].Ort >= 0) break; }
        var (von, wie) = new[] { ("Sturz", d.Sturz), ("Steine", d.Stein), ("Lawine", d.Lawine), ("Eis", d.Serac), ("Spalte", d.Spalte), ("Wechte", d.Wechte) }.MaxBy(x => x.Item2); return ("Vorsicht", $"{von}, {(m.Chance >= .05 ? "über 5" : m.Chance >= .01 ? "1 bis 5" : m.Chance >= .003 ? "0,3 bis 1" : "unter 0,3")} %");
    }

    // ---- Expeditionen -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>--ohneteil: Dieses Teil bleibt zuhause (FIX-16).</summary>
    public static string OhneTeil = Environment.GetEnvironmentVariable("OHNETEIL") ?? "";
    private static readonly string[] Teile = { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, "biwaksack", "schlafsack" };
    /// <summary>Ist einer von ihnen die Figur des Spielers, als „chef“ oder „mitglied“? Gefragt wird er nicht, und Fragen an den Leiter beantwortet er wie ein gewöhnlicher (FIX-13 B, Funde 12 und 29).</summary>
    public static string Spieler { get; set; } = "";
    public static int Alleinfragen, AlleinObwohlAndere, StehtStill;
    private static string heuteStill(Expedition e) => $"Tag {e.TagNr} {string.Join(" ", e.Angriff!.Leute.Select(e.Von).Select(q => $"{q.Nummer % 100}:Lager{q.Wo} {q.M.Koerper.Energie:0}/{q.M.Koerper.Obergrenze:0} krank {q.M.Koerper.Hoehenkrankheit:0} bekannt {q.Bekannt} Pause {q.Pause}"))} Weg {string.Join("-", e.Angriff.Weg)} wartet {e.Angriff.WartetHeute} los {e.Angriff.Aufgebrochen}";
    private static void Antworte(Expedition e)
    {
        if (e.LagerFrage is { } f) e.Waehle(f.Lager, f.Wege[0]); if (e.Fragt is not null) { if (e.KannNochmal && e.Versuche < 4) e.NochEinVersuch(); else e.FahrHeim(); }
        if (e.AlleinFrage) { Alleinfragen++; if (e.Da.Any(x => !x.Hochtraeger && !x.WarOben && !x.BleibtUnten && x.Nummer != e.Leiter)) AlleinObwohlAndere++; e.GehtAllein(true); }
    }
    private static Tour Expedition(Spielkern haupt, Spielkern k, Messberg b, string route, int nr, bool flaschen, TextWriter? spur = null)
    {          // flaschen: Es geht auf einen Achttausender. Je Messung gehen alle mit oder alle ohne (EICHEN-J Punkt 1)
        var w = new Zufall($"berge|{b.Name}|{nr}"); double x = w.Random() * b.Teams.Sum(t => t.Anteil); int i = 0; while (i < b.Teams.Length - 1 && (x -= b.Teams[i].Anteil) >= 0) i++; int[] st_ = Environment.GetEnvironmentVariable("SPURK") is { } sk ? sk.Split('/').Select(int.Parse).ToArray() : b.Teams[i].Koennen; int stufe = st_[0]; var (kl, tr) = b.Expedition![nr % b.Expedition.Length]; var g = k.Gelaende!;
        // Eine Firma kommt mit ihren Gästen und Führern, wie die Tabelle es für das Jahr nennt (P166, FIX-18). Gäste haben Können 4, die Führer das des Teams
        var wem = Mischung ? Traegermischung.Lose(b.Name, nr, b.Jahr) : Wem; int gaeste = 0; if (wem == Traegerschaft.Firma && haupt.Teamregeln.Firmen.Everest(b.Jahr, "sued") is { Teams: > 0 } fg) { (kl, tr, gaeste) = (fg.Kunden + fg.FuehrerAusland, fg.FuehrerNepal, fg.Kunden); st_ = Enumerable.Range(0, kl).Select(j => j < fg.FuehrerAusland ? stufe : 4).ToArray(); } var linie = Linie.Aus(g.Route(route)!); double basis = g.Z[linie.Start];
        typeof(Spielkern).GetMethod("Frisch", (System.Reflection.BindingFlags)(-1))!.Invoke(k, null); typeof(Spielkern).GetMethod("SetzeWuerfel", (System.Reflection.BindingFlags)(-1))!.Invoke(k, new object[] { w }); var beginn = new DateOnly(b.Jahr, b.Monate.Von, 25); var l = Leute(haupt, b.Wer, Enumerable.Range(0, kl).Select(j => st_[j % st_.Length]).ToArray(), nr, w, b.Jahr); Praege(haupt, b, l); for (int j = 0; j < kl; j++) l[j].Nummer = 1_000_000 + nr % 1000 * 100 + j; l[0][Faehigkeit.Fuehrung] = Math.Max(6, stufe);
        // --gemischt: wie in der Welt, nach Berg, Jahr und Ansicht (EICHEN-N Punkt 9). Was bis dahin schon jemand geschafft hat, steht in glaube.json
        int[]? ohne = null; if (flaschen && Gemischt) { var wahl = haupt.Flaschenwahl; double hoch = g.Z[linie.Ziel]; var leuteP = l.Select(q => new Person(q.Koennen.Select(z => (double)z).ToArray()) { Nummer = q.Nummer, Wesen = Wesenszuege.Von(q, haupt.Eigenschaften) }).ToArray(); ohne = wahl.Ohne(leuteP[0], leuteP, hoch, p => p.Wesen.Hat(Wesen.Visionaer) || !haupt.Glaube.GiltAlsUnmoeglich(Unmoegliches.OhneFlasche, b.Jahr, hoch)); flaschen = ohne.Length < leuteP.Length; }      // jeder für sich (EICHEN-P)
        flaschen = flaschen && !OhneSauerstoff; var alle = new List<Mitglied>(); foreach (var q in l) { typeof(Kartei).GetMethod("Leihe", (System.Reflection.BindingFlags)(-1))!.Invoke(k.Kartei, new object[] { q }); k.Koerperregeln.BeginneTour(k.Koerper(q.Nummer), w, beginn, basis); var m = k.Mitglied(q.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teile), 6); if (Spieler.Length > 0 && alle.Count == (Spieler == "chef" ? 0 : 1)) m = new Mitglied(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Gemuet = m.Gemuet, Spieler = true, Vertraut = m.Vertraut, Mag = m.Mag, Steht = m.Steht }; m.Ziel = Zielgewicht.Gross; m.Geher.KenntWeg = true; alle.Add(m); }
        List<Mitglied> ht; try { ht = k.StelleHochtraeger(b.Ziel.Length > 0 ? b.Ziel : g.Route(route)!.Ziel, gaeste > 0 ? new[] { 0, 0, tr, 0 } : Spielkern.Hochtraegerwunsch(tr), basis, beginn, gaeste > 0 ? "Nepal" : null).ToList(); } catch (ArgumentException) { ht = new(); } if (k.Unterwegs.Rechnung.BrauchtHaken(linie.Weg(g, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht)) && k.Welt!.Jahr.Neuestes(Teil.Trittleitern) is { } lt) foreach (var m in alle) m.Geher.Ausstattung[Teil.Trittleitern] = new Geraet(lt) { Gekauft = b.Jahr }; alle.AddRange(ht); var nrn = ht.Select(h => h.Nummer).ToHashSet(); var a = new Tour { Exp = true, Leute = kl, Traeger = ht.Count, Koennen = new[] { stufe }, Los = true };
        if (k.PlaneExpedition(l[0].Nummer, alle, nrn, linie, beginn, flaschen, ohne: flaschen ? ohne : null, gaeste: l.TakeLast(gaeste).Select(q => q.Nummer).ToArray()) is not { } v) { a.Los = false; (a.Ursache, a.Genau) = ("nicht los", "kein Plan"); return a; }
        a.Lager = v.Plan.Hoehen; a.Wem = wem; var e = k.BeginneExpedition(v, alle, nrn, l[0].Nummer, beginn, b.Tage, 18, gehoert: a.Wem, gaeste: l.TakeLast(gaeste).Select(q => q.Nummer).ToHashSet()); a.Flaschen = v.Plan.Flaschen; if (Nachsehen is { } sehen) { sehen(k, e, beginn); return a; } spur?.WriteLine($"{b.Name} {nr}: {kl}+{ht.Count} Können {stufe}, Lager {string.Join("/", v.Plan.Hoehen.Select(h => $"{h:0}"))}, Plan {v.Plan.Tage:0} Tage (Aufbau {v.Plan.Aufbau.Mitte:0}, Anpassen {v.Plan.RundenTage:0}), {v.Plan.Kg:0} kg{(v.Plan.Flaschen ? ", mit Flaschen" : "")}{(v.Plan.Gipfelseile ? ", mit Gipfelseilen" : "")}; Lasten je Lager {string.Join("/", v.Plan.Bedarf.Select(q => $"{q.Kg:0}"))}; {string.Join(", ", v.Plan.Leute.GroupBy(q => q.Rolle).Select(q => $"{q.Key} {q.Count()}"))}");
        if (spur is not null)
        {
            var kraft = typeof(Expedition).GetMethod("Kraft", (System.Reflection.BindingFlags)(-1))!; double tempo = 400 / (150 + 50.0 * Math.Max(1, e.Leute[0].M.Wer[Faehigkeit.Ausdauer]));
            for (int s = 0; s <= e.Letztes; s++) { var et = Enumerable.Range(4, Math.Max(1, b.Tage / 5 - 4)).Select(t => e.Berg.Etappe(s, beginn.AddDays(t * 5), false)).MinBy(q => q.Stunden)!; double z0 = e.Lager[s].Hoehe, z1 = s < e.Letztes ? e.Lager[s + 1].Hoehe : e.Gipfelhoehe; double En(double last, bool hin) => (double)kraft.Invoke(e, new object[] { e.Leute[0], hin ? s : s + 1, hin ? s + 1 : s, (hin ? et.Stunden * (1 + .34 * last) : et.StundenHinunter) * tempo, last, et, false, !hin })!; spur.WriteLine($"   Etappe {s}: {z0:0} bis {z1:0} m, {z1 - z0:0} hm, {et.Stunden * tempo:0.0} h hinauf ({(z1 - z0) / et.Stunden / tempo:0} hm je h), {et.StundenHinunter * tempo:0.0} h hinunter, steil {et.Steil * 100:0} %, Wert {et.Schwerste}, Energie leicht {En(.3, true):0}, schwer {En(.8, true):0}, hinunter {En(0, false):0}, Gefahr {et.Chance * 100:0.00} % tot {et.Tot * 100:0} % {et.Ursache}"); }
        }
        if (spur is not null) for (int t = 0; t < b.Tage; t += 5)
        {
            var d = beginn.AddDays(t); var ka = (Expeditionskarte)e.Berg; spur.WriteLine($"   Schnee {d:dd.MM.} {e.Berg.Wetter(d)}: " + string.Join(" | ", Enumerable.Range(0, e.Letztes + 1).Select(s => $"{e.Berg.Etappe(s, d, false).Stunden * 400 / (150 + 50.0 * Math.Max(1, e.Leute[0].M.Wer[Faehigkeit.Ausdauer])):0.0} h " + string.Join("", Enumerable.Range(ka.Lager[s], ka.Lager[s + 1] - ka.Lager[s]).GroupBy(i => (int)k.Welt!.Schnee.Lage(d, 9).Stufe(ka.Hinauf.Stellen[i].FeldBis)).OrderBy(q => q.Key).Select(q => $"{q.Key}x{q.Count()} ")))));
        }
        if (spur is not null && Environment.GetEnvironmentVariable("WEG") is not null)
        {
            var gel = k.Welt!.Gelaende; var sts = ((Expeditionskarte)e.Berg).Hinauf.Stellen; foreach (var bnd in sts.GroupBy(qq => (int)(gel.Z[qq.FeldVon] / 200)))
            {
                var fel = bnd.SelectMany(qq => qq.Glieder).Select(qq => qq.Feld).ToArray(); double M(Func<int, double> wer_) => fel.Average(wer_);
                spur.WriteLine($"   Weg {bnd.Key * 200} m: {bnd.Count()} Stellen, {bnd.Sum(qq => qq.LaengeM):0} m, steil {M(qq => gel.Steil[qq]):0} (höchstens {fel.Max(qq => gel.Steil[qq])}), Eis {M(qq => gel.Eis[qq]):0.0} (höchstens {fel.Max(qq => gel.Eis[qq])}), Fels höchstens {fel.Max(qq => gel.Fels[qq])}, Lawinenhang {M(qq => gel.LawinenHang[qq] != 0 ? 100 : 0):0} %, von oben {string.Join("/", gel.Lawinen.Select(la => $"{M(qq => la[qq]):0.0}"))}, Serac {M(qq => gel.Serac[qq]) * 1000:0.00} je 1000 Tage, Stein {M(qq => gel.Stein[qq]) * 1e6:0}");
            }
        }
        if (spur is not null && Environment.GetEnvironmentVariable("LAWINE") is not null) for (int s0 = 0; s0 <= e.Letztes; s0++)
        {
            var ale = Enumerable.Range(0, b.Tage).Select(t => e.Berg.Etappe(s0, beginn.AddDays(t), false)).ToArray(); var sch = e.Lager[s0];
            spur.WriteLine($"   Lawine {s0}: Stein {ale.Average(q => q.Anteile![1]) * 100:0.000} %, los {ale.Average(q => e.Berg is Expeditionskarte xk && xk.Aufbruch?.Invoke(q.Stunden, q.Gefroren) is { } lo ? lo : 9):0.0}, gefroren {ale.Average(q => q.Gefroren):0.0} von {ale.Average(q => q.Stunden):0.0} h, Sturz {ale.Average(q => q.Anteile![0]) * 100:0.000} %, Mittel {ale.Average(q => q.Anteile![3]) * 100:0.000} %, Mitte {ale.Select(q => q.Anteile![3]).Order().ElementAt(b.Tage / 2) * 100:0.0000} %, höchstens {ale.Max(q => q.Anteile![3]) * 100:0.00} %, Tage über ,1 %: {ale.Count(q => q.Anteile![3] > .001)}, Eis {ale.Average(q => q.Anteile![2]) * 100:0.000} %; Neuschnee " + string.Join(" ", Enumerable.Range(0, b.Tage).Select(t => $"{k.Welt!.Schnee.Lage(beginn.AddDays(t), 9).Neuschnee(((Expeditionskarte)e.Berg).Hinauf.Stellen[((Expeditionskarte)e.Berg).Lager[s0]].FeldVon):0}")));
        }
        int Zu() => (int)typeof(Expedition).GetField("_ungefaehrlich", (System.Reflection.BindingFlags)(-1))!.GetValue(e)!; var runde = typeof(Expedition).GetMethod("BrauchtRunde", (System.Reflection.BindingFlags)(-1))!;
        string Woran_()
        {
            if (e.Angriff is { Zurueck: false }) return "Angriff"; var fit = e.Da.Where(q => !q.Hochtraeger && !q.BleibtUnten && q.M.Koerper.Hoehenkrankheit < 46 && Koerperregeln.Schlimmste(q.M.Koerper) < Stufe.Mittel).ToArray();
            if (e.Berg.Wetter(e.Heute) != Phase.Gut || e.Berg.ObenSturm(e.Heute)) return "Wetter"; if (Zu() > 0) return "Verhältnisse"; if (fit.Length < 2) return "Krank"; if (e.NaechstesLager <= e.Fest) return "Aufbau"; if (!e.Voll) return "Vorräte"; return fit.Count(q => !(bool)runde.Invoke(e, new object[] { q })!) < 2 ? "Anpassen" : "Leerlauf";
        }
        if (spur is not null) FelderZeigen(k.Gelaende!, route, spur);
        if (spur is not null && Environment.GetEnvironmentVariable("SCHNEE") is not null)
        {
            var ka0 = (Expeditionskarte)e.Berg; var v0 = (Vorausschau)typeof(Expeditionskarte).GetFields((System.Reflection.BindingFlags)(-1)).First(f => f.FieldType == typeof(Vorausschau)).GetValue(ka0)!; var gl = k.Gelaende!; var felder = gl.Route(route)!.Felder.Where(f => gl.LawinenHang[f] != 0).Distinct().ToArray(); var je = new double[4]; double cm = 0;
            for (int d = 0; d < 360; d++) { var t0 = beginn.AddDays(d % 60).AddYears(d / 60); var sch = v0.U.Rechnung.V.Schnee(t0, 5); foreach (int f in felder) je[(int)sch.Lawinenstufe(f)] += 1.0 / felder.Length / 3.6; for (int u = 4; u < 24; u += 8) cm += k.Welt!.Wetter.Um(k.Welt!.Zone, 6500, t0, u).SchneeCm; }
            spur.WriteLine($"   SCHNEE {b.Name}: {cm / 12:0} cm im Monat, ruhig {je[0]:0.0} mäßig {je[1]:0.0} groß {je[2]:0.0} sehr groß {je[3]:0.0} % der Tage, {felder.Length} Felder");
        }
        if (spur is not null && Environment.GetEnvironmentVariable("TMPX") is { } tx)
        {
            var ka = (Expeditionskarte)e.Berg; var wer = (IReadOnlyList<Mitglied>)typeof(Expeditionskarte).GetField("_wer", (System.Reflection.BindingFlags)(-1))!.GetValue(ka)!; var vv = (Vorausschau)typeof(Expeditionskarte).GetField("_v", (System.Reflection.BindingFlags)(-1))!.GetValue(ka)!; var dt = beginn.AddDays(int.Parse(tx)).ToDateTime(new TimeOnly(9, 0));
            foreach (bool ab in new[] { false, true }) for (int ii = ka.Lager[e.Letztes]; ii < ka.Lager[e.Letztes + 1]; ii++) { var st = ab ? ka.Hinunter.Stellen[ka.Hinunter.Stellen.Count - 1 - ii] : ka.Hinauf.Stellen[ii]; if (vv.Stelle(wer, st, Technik.Ueblich, dt, ab) is { } sb) spur.WriteLine($"  T {(ab ? "ab" : "auf")} {g.Z[st.FeldVon]:0} m {st.Hoehenmeter:0} hm {st.LaengeM:0} m Wert {st.Wert} {g.Bausteine[g.Baustein[st.FeldVon]]} {sb.Stunden * 60:0} min {(sb.Abseilen ? "abseilen" : st.Klettern ? sb.Wie.Seil.ToString() : "gehen")} En {sb.Energie[0]:0.0} Summe {sb.Summe[0]:0.0} Sturz {sb.Sturz * 100:0.000} | {string.Join(" ", st.Glieder.Select(q => $"{q.Feld}:{g.Steil[q.Feld]}°F{g.Fels[q.Feld]}E{g.Eis[q.Feld]}"))}"); }
        }
        int still = 0; bool versucht = false; while (e.Stand == Expeditionsstand.Laeuft)
        {
            if (Spieler.Length > 0) { Antworte(e); if (e.Stand != Expeditionsstand.Laeuft) break; if (e.Angriff is { Zurueck: false } sa && sa.Leute.Select(e.Von).All(q => q.Heute == Tagwerk.Ruhen) && e.Berg.Wetter(e.Heute) == Phase.Gut && !e.Berg.ObenSturm(e.Heute)) { if (++still == 5) { StehtStill++; if (Environment.GetEnvironmentVariable("STILL") is not null) Console.WriteLine($"     still: {b.Name} {nr} {heuteStill(e)}"); spur?.WriteLine("   STEHT STILL"); } } else if (e.Angriff is null || e.Angriff.Leute.Select(e.Von).Any(q => q.Heute != Tagwerk.Ruhen)) still = 0; }
            var heuteWoran = Woran_(); a.Tage[heuteWoran] = a.Tage.GetValueOrDefault(heuteWoran) + 1; var angriff = e.Angriff;
            var vor = e.Leute.ToDictionary(q => q.Nummer, q => (q.M.Lebt, q.Wo, q.WarOben)); var heute = e.Heute; int ab = e.Ereignisse.Count; bool stehen = e.NaechstesLager > e.Fest; if (stehen && a.SteheTag == 0) a.SteheTag = e.TagNr; k.RechneTag();
            int abschnitt = versucht ? 2 : stehen || angriff is not null || e.Angriff is not null ? 1 : 0; if (e.Leute.Any(q => q.Heute == Tagwerk.Gipfelgang)) versucht = true;
            var eg = e.Berg.Etappe(e.Letztes, heute, false); if (spur is not null && e.Angriff is { Zurueck: false } ang && ang.Leute.Select(e.Von).Any(q => q.Wo == e.Letztes)) { var ko = typeof(Expedition).GetMethod("Kosten", (System.Reflection.BindingFlags)(-1))!; var te = typeof(Expedition).GetMethod("Tempo", (System.Reflection.BindingFlags)(-1))!; var bt = e.Berg.Etappe(e.Letztes, e.Heute, false); spur.WriteLine("   G " + string.Join(", ", ang.Leute.Select(e.Von).Select(q => { double te1 = (double)te.Invoke(null, new object[] { q })!; return $"{q.M.Koerper.Energie:0} gegen {(double)ko.Invoke(e, new object[] { q, bt.Stunden * te1, bt.StundenHinunter * te1, bt })!:0}"; })) + $" ({bt.Stunden:0.0}+{bt.StundenHinunter:0.0} h, {e.Berg.Wetter(e.Heute)}, Sturm {e.Berg.ObenSturm(e.Heute)})"); } if (spur is not null) spur.WriteLine($"{heute:dd.MM.} Lager {e.NaechstesLager - 1}/{e.Letztes} {k.Welt!.WetterAn(e.Lager[^1].Feld, heute, 12).Wind} {e.Berg.Wetter(heute)} [{eg.Stunden * 400 / (150 + 50.0 * Math.Max(1, e.Leute[0].M.Wer[Faehigkeit.Ausdauer])):0.0}+{eg.StundenHinunter:0.0} h, {eg.Chance * 100:0.0} %] <{string.Join("/", e.Lager.Select(q => $"{q.MaterialKg:0},{q.Rationen:0},{q.Flaschen:0}"))} voll {e.Voll} reicht {e.ReichtFuer}>: " + string.Join(" ", e.Leute.Select(q => $"{(q.Hochtraeger ? "h" : "")}{(q.M.Lebt ? q.Heim ? "heim" : q.Heute.ToString() : "tot")}{vor[q.Nummer].Wo}>{q.Wo}({q.M.Koerper.Energie:0}/{q.M.Koerper.Anpassung:0})")) + " | " + string.Join(", ", e.Ereignisse.Skip(ab).Select(x => x.Kennung).Distinct()));
            if (spur is not null && angriff is not null) spur.WriteLine($"   A {heute:dd.MM.} {string.Join(" ", angriff.Leute.Select(e.Von).Select(q => $"{q.Heute}{vor[q.Nummer].Wo}>{q.Wo}({q.M.Koerper.Energie:0})"))} Weg {string.Join("-", angriff.Weg)} {(angriff.WartetHeute ? "wartet" : "")} {(angriff.Zurueck ? "zurück " + angriff.Grund : "")} {(angriff.Geschafft ? "OBEN" : "")}");
            foreach (var q in e.Leute) { int weit = q.Heute switch { Tagwerk.LastenTragen or Tagwerk.WegVorbereiten or Tagwerk.SeilePruefen => 2, _ => Math.Abs(q.Wo - vor[q.Nummer].Wo) }; if (vor[q.Nummer].Lebt && weit > 0 && !q.Heim) { a.Gaenge[q.Hochtraeger ? 1 : 0] += weit; if (!q.Hochtraeger) a.Wege[abschnitt] += weit; string wk = (q.Hochtraeger ? "h " : "") + q.Heute; a.Hin[wk] = a.Hin.GetValueOrDefault(wk) + weit; } }
            foreach (var q in e.Leute) if (vor[q.Nummer].Lebt && !q.M.Lebt) a.Tote.Add(new(Woran(q.M.Koerper.Ursache), vor[q.Nummer].WarOben || q.WarOben || q.Heute.ToString().Contains("Hinunter"), $"ab Lager {vor[q.Nummer].Wo} ({q.Heute})", q.Hochtraeger, q.Heute == Tagwerk.Gipfelgang ? q.WarOben || angriff?.Geschafft == true ? "Gipfeltag hinunter" : "Gipfeltag hinauf" : vor[q.Nummer].WarOben ? "Abstieg danach" : vor[q.Nummer].Wo == 0 && q.Wo == 0 && q.Heute is Tagwerk.Ruhen or Tagwerk.Frei ? "Basislager" : angriff?.Leute.Contains(q.Nummer) == true ? "Weg zum Gipfel" : "Aufbau", Math.Clamp(/* FIX-17: wo er verunglueckt ist, nicht die oberste Etappe seines Weges */ q.Unfallort is { } uo && Array.IndexOf(Wege, Woran(q.M.Koerper.Ursache)) >= 0 ? uo : q.Heute.ToString().Contains("Hinunter") ? vor[q.Nummer].Wo - 1 : vor[q.Nummer].Wo, 0, e.Letztes)));
        }
        a.Dauer = e.TagNr; (a.Gelaende, a.Gruppe) = (e.Gelaende.ToString(), e.Plan.Gipfelgruppe); a.Versuche = e.Versuche; a.LeuteOben = e.Leute.Count(q => q.WarOben && !q.Hochtraeger); a.Ohne = e.Plan.Flaschen ? e.Plan.Ohne.Count : kl; a.ObenOhne = e.Leute.Count(q => q.WarOben && !q.Hochtraeger && !e.MitFlasche(q)); a.Oben = e.Oben.Count > 0; a.Ganz = e.TagNr * 24; a.ErsterTag = e.Gipfel.Count > 0 ? e.Gipfel.Min(q => q.Tag).DayNumber - beginn.DayNumber + 1 : 0; if (!a.Oben) (a.Ursache, a.Genau) = (e.Stand switch { Expeditionsstand.ZeitVorbei or Expeditionsstand.ZeitReichtNicht => "Zeit", Expeditionsstand.KeinerMehrFuerDenGipfel => "Kraft", Expeditionsstand.ZuGefaehrlich => "Vorsicht", Expeditionsstand.NachUnglueckSchluss => "Unglück", Expeditionsstand.KriseOhneAusweg when e.KeinAusweg is { } kein => "Krise, " + (kein.Any(n => n.Warum == Hinderungsgrund.ZuGefaehrlich) ? "zu gefährlich" : "Zeit"), _ => e.Stand.ToString() }, $"Lager {e.NaechstesLager - 1} von {e.Letztes}, Versuche {e.Versuche}");
        if (!a.Oben)
        {
            var um = e.Umgekehrt.Where(g => g != Umkehrgrund.Keiner).ToArray(); var voll = a.Tage.Where(t => t.Key is not ("Aufbau" or "Angriff")).OrderByDescending(t => t.Value).FirstOrDefault();
            a.Grund = um.Length > 0 ? um[^1] switch { Umkehrgrund.Verhaeltnisse or Umkehrgrund.ZuSpaet => "Verhältnisse", Umkehrgrund.Vorraete => "Vorräte", var gu => gu.ToString() } : e.Stand switch { Expeditionsstand.NachUnglueckSchluss or Expeditionsstand.AlleTot => "Unfall", Expeditionsstand.ZuGefaehrlich or Expeditionsstand.KriseOhneAusweg => "Verhältnisse", Expeditionsstand.KeinerMehrFuerDenGipfel => "Krank", _ => voll.Value * 5 < a.Tage.Values.Sum() ? "Weg zu schwer" : voll.Key };
        }
        spur?.WriteLine($"Stand {e.Stand}, umgekehrt {string.Join(" ", e.Umgekehrt)}, Tag {e.TagNr}");
        foreach (var q in e.Leute) if (!q.Hochtraeger) Wer(a, q.M, a.Koennen.Max(), q.WarOben, false);
        Rettung(a, e.Ereignisse, k); if (Orte && a.Tote.Count > 0) Verorte(a, (Expeditionskarte)e.Berg, e.Letztes, beginn, k.Gelaende!);
        k.BeendeExpedition(); return a;
    }

    // ---- Laufen und zeigen ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Zum Ausprobieren: andere Zahlen, ohne die Dateien zu ändern, etwa bewegung.sturz.x=0.1 oder koerper.hoehe.vertraegt_m={...}. Mehrere mit Strichpunkt.</summary>
    public static string Setze = "";
    /// <summary>Alle Achttausender-Teams gehen ohne Flaschen (--ohne). Sonst alle mit. Vor etwa 1980 plant der Leiter trotzdem mit, weil es als unmöglich gilt (P195).</summary>
    public static bool OhneSauerstoff;
    /// <summary>Jedes Team nimmt Flaschen oder nicht, so wie es das in der Welt täte (--gemischt). Und wem die Expeditionen gehören (--wem).</summary>
    public static bool Gemischt; public static Traegerschaft Wem;
    /// <summary>--mischung: Wem jede Expedition gehört, wird ausgelost wie in der Welt, mit den Anteilen aus traegerschaft.json rund um das Jahr (EICHEN-Q).</summary>
    public static bool Mischung;
    /// <summary>--jahr: dieselben Leute in einem anderen Jahr, 0 lässt es, wie es beim Berg steht.</summary>
    public static int ImJahr;
    internal static Spielkern Haupt()
    {
        var k = KletterHilfe.Neu(1); if (Setze.Length == 0) return k; var alle = (BindingFlags)(-1);
        foreach (string s in Setze.Split(';')) { int g = s.IndexOf('='); var pfad = s[..g].Split('.'); var ganz = JsonNode.Parse(k.Daten![pfad[0]].GetRawText())!; var n = ganz; foreach (string p in pfad[1..^1]) n = n is JsonArray a ? a[int.Parse(p)]! : n![p] ?? throw new ArgumentException($"{s}: {p} gibt es nicht"); var neu = JsonNode.Parse(s[(g + 1)..]); if (n is JsonArray b) b[int.Parse(pfad[^1])] = neu; else { if (n![pfad[^1]] is null) throw new ArgumentException($"{s}: {pfad[^1]} gibt es nicht"); n[pfad[^1]] = neu; } typeof(Datenbestand).GetMethod("Fuege", alle)!.Invoke(k.Daten, new object[] { pfad[0], JsonDocument.Parse(ganz.ToJsonString()) }); }
        // Was schon aus den alten Zahlen gebaut ist, muss neu gebaut werden
        foreach (var f in typeof(Spielkern).GetFields(alle)) if (f.FieldType == typeof(Datenbestand) && f.Name.EndsWith("Aus", StringComparison.Ordinal)) f.SetValue(k, null); return k;
    }

    public static Tour[] Miss(Spielkern haupt, Messberg b, int zahl, int jeWelt = 50, int ab = 0)
    {
        var blatt = Blattregal.Von(haupt).Hole(b.Karte); if (blatt.Route(b.Route) is null) throw new ArgumentException($"{b.Name}: die Route {b.Route} gibt es nicht"); bool exp = b.Expedition is not null; if (exp) jeWelt = 1; bool flaschen = exp && blatt.Hoehe(blatt.Route(b.Route)!.Felder[^1]) >= 8000;
        var l = new Tour[zahl]; int pakete = (zahl + jeWelt - 1) / jeWelt;
        Parallel.ForEach(Partitioner.Create(Enumerable.Range(0, pakete), EnumerablePartitionerOptions.NoBuffering), new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, p =>
        {
            Spielkern k; lock (haupt) k = Vergleich.FuerBlatt(haupt, blatt, b.Jahr, 9000 + ab / jeWelt + p); lock (Probe) Probekarte(k.Gelaende!, b.Route);
            for (int i = p * jeWelt; i < Math.Min(zahl, (p + 1) * jeWelt); i++) l[i] = exp ? Expedition(haupt, k, b, b.Route, ab + i, flaschen) : Eine(haupt, k, b, b.Route, ab + i);
        });
        if (Environment.GetEnvironmentVariable("LISTE") is { Length: > 0 } wohin) File.AppendAllLines(wohin, l.Select((t, i) => Zeile(b, t, ab + i))); return l;
    }
    /// <summary>LISTE=Datei: Jede Tour eine Zeile, zum Auswerten (EICHEN-M). An der Rechnung ändert das nichts.</summary>
    private static string Zeile(Messberg b, Tour t, int nr) => JsonSerializer.Serialize(new { berg = b.Name, nr, Wem = t.Wem.ToString(), t.Flaschen, t.Los, t.Leute, t.Traeger, t.Oben, t.LeuteOben, t.Ohne, t.ObenOhne, t.Koennen, t.Ursache, t.Genau, t.Grund, t.Versuche, t.Gelaende, t.Gruppe, t.Auf, t.Ganz, t.ErsterTag, t.Lager, t.Tage, t.Not, t.Gerettet, t.Gesucht, t.Einsaetze, t.Schwer, Tote = t.Tote.Select(q => new { q.Woran, q.Hinunter, q.Wo, q.Hochtraeger, q.Wann, q.Etappe }) }, new JsonSerializerOptions { IncludeFields = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

    private static string Reihe(IEnumerable<string> x, int hoechstens = 6) { var l = x.ToArray(); return string.Join(", ", l.GroupBy(s => s).OrderByDescending(g => g.Count()).Take(hoechstens).Select(g => $"{g.Key} {100.0 * g.Count() / l.Length:0} %")); }
    public static void Zeige(Messberg b, Tour[] l, double sekunden, TextWriter aus, bool genau)
    {
        var los = l.Where(t => t.Los).ToArray(); int leute = los.Sum(t => t.Leute), alle = los.Sum(t => t.Leute + t.Traeger); var tote = los.SelectMany(t => t.Tote).ToArray(); double anteil = tote.Length * 100.0 / Math.Max(1, alle), fehler = Math.Sqrt(Math.Max(1, tote.Length)) * 100 / Math.Max(1, alle);
        aus.WriteLine($"{b.Name + (OhneSauerstoff && b.Expedition is not null ? " ohne" : ""),-14} los {100.0 * los.Length / l.Length,3:0} %, oben {100.0 * los.Count(t => t.Oben) / Math.Max(1, los.Length),3:0} % der Teams, {100.0 * los.Sum(t => t.LeuteOben) / Math.Max(1, leute),3:0} % der Leute (echt {b.Oben?.ToString() ?? "?"}); Tote {anteil:0.000} +/- {fehler:0.000} von 100 (echt {b.Tote?.ToString() ?? "?"}); {l.Length} Touren, {leute} Leute, {sekunden:0} s");
        if (tote.Length > 0) aus.WriteLine($"     Tote {tote.Length}: {Reihe(tote.Select(t => t.Woran))}; hinunter {100.0 * tote.Count(t => t.Hinunter) / tote.Length:0} %{(alle > leute ? $"; Hochträger {100.0 * tote.Count(t => t.Hochtraeger) / Math.Max(1, los.Sum(t => t.Traeger)):0.00}, Mitglieder {100.0 * tote.Count(t => !t.Hochtraeger) / Math.Max(1, leute):0.00} von 100" : "")}");
        if (los.Any(t => !t.Oben)) aus.WriteLine($"     Umgekehrt: {Reihe(los.Where(t => !t.Oben).Select(t => t.Ursache), 10)}"); if (l.Any(t => !t.Los)) aus.WriteLine($"     Nicht los: {Reihe(l.Where(t => !t.Los).Select(t => t.Genau))}");
        var ob = los.Where(t => t.Oben && t.Auf > 0).Select(t => t.Auf).Order().ToArray(); if (ob.Length > 0) aus.WriteLine($"     Stunden hinauf {ob[ob.Length / 2]:0.0} (10 bis 90 %: {ob[ob.Length / 10]:0.0} bis {ob[ob.Length * 9 / 10]:0.0}), ganze Tour {los.Where(t => t.Oben).Select(t => t.Ganz).Order().ElementAt(ob.Length / 2):0.0}"); var erst = los.Where(t => t.ErsterTag > 0).Select(t => t.ErsterTag).Order().ToArray(); if (erst.Length > 0) aus.WriteLine($"     erster Gipfel Tag {erst[erst.Length / 2]}");
        if (los.Any(t => t.Exp && t.Tage.Count > 0)) { aus.WriteLine($"     Woran gescheitert: {Reihe(los.Where(t => !t.Oben).Select(t => t.Grund), 10)}"); var mt = tote.Where(t => !t.Hochtraeger).ToArray(); aus.WriteLine($"     Mitglieder tot {mt.Length}: {Reihe(mt.Select(t => t.Woran), 9)} | wann {Reihe(mt.Select(t => t.Wann), 9)}"); aus.WriteLine($"     Tage: {string.Join(", ", los.SelectMany(t => t.Tage).GroupBy(t => t.Key).OrderByDescending(g => g.Sum(x => x.Value)).Select(g => $"{g.Key} {(double)g.Sum(x => x.Value) / los.Length:0}"))}, Versuche je Expedition {los.Average(t => (double)t.Versuche):0.0}"); aus.WriteLine($"     Wege je Mitglied: Aufbau {los.Sum(t => t.Wege[0]) / (double)leute:0.0}, bis erster Gipfelversuch {los.Sum(t => t.Wege[1]) / (double)leute:0.0}, danach {los.Sum(t => t.Wege[2]) / (double)leute:0.0}; alle Lager stehen am Tag {los.Where(t => t.SteheTag > 0).Select(t => (double)t.SteheTag).DefaultIfEmpty(0).Average():0} ({los.Count(t => t.SteheTag > 0)} von {los.Length}), Dauer {los.Average(t => (double)t.Dauer):0} Tage"); aus.WriteLine($"     Etappen je Mitglied {los.Sum(t => t.Gaenge[0]) / leute:0}, je Träger {los.Sum(t => t.Gaenge[1]) / Math.Max(1, alle - leute):0}: {string.Join(", ", los.SelectMany(t => t.Hin).GroupBy(t => t.Key).OrderByDescending(g => g.Sum(x => x.Value)).Take(12).Select(g => $"{g.Key} {(double)g.Sum(x => x.Value) / (g.Key[0] == 'h' ? Math.Max(1, alle - leute) : leute):0.0}"))}"); }
        var nt = los.SelectMany(t => t.Naechte).ToArray(); if (nt.Length > 0) aus.WriteLine($"     Schätzung bis oben, {nt.Length} mal gefragt: Nächte geschätzt {nt.Average(q => q.Geschaetzt):0.00}, gebraucht {nt.Average(q => q.Gebraucht):0.00}, daneben im Mittel {nt.Average(q => Math.Abs(q.Geschaetzt - q.Gebraucht)):0.00}, höchstens eine {100.0 * nt.Count(q => Math.Abs(q.Geschaetzt - q.Gebraucht) <= 1) / nt.Length:0} %; Stunden geschätzt {nt.Average(q => q.Sagt):0.0}, gebraucht {nt.Average(q => q.Ist):0.0}");
        // Wie oft nach einem Todesfall trotzdem noch einer hinaufkommt (EICHEN-J Punkt 4)
        var sicher = los.SelectMany(t => t.BisSicher).Order().ToArray(); int inNot = los.Sum(t => t.Not); if (inNot > 0) aus.WriteLine($"     In Not {inNot} ({100.0 * inNot / Math.Max(1, leute):0.00} von 100 Leuten), gerettet {los.Sum(t => t.Gerettet)}, gesucht {los.Sum(t => t.Gesucht)}, Einsätze {los.Sum(t => t.Einsaetze)}{(sicher.Length > 0 ? $"; bis in Sicherheit im Mittel {sicher.Average():0.0} Stunden, die Hälfte in {sicher[sicher.Length / 2]:0.0}" : "")}");
        var mit = los.Where(t => t.Exp && t.Tote.Any()).ToArray(); if (mit.Length > 0) aus.WriteLine($"     Mit Toten {100.0 * mit.Length / los.Length:0} % der Expeditionen, davon oben {100.0 * mit.Count(t => t.Oben) / mit.Length:0} %; ohne Tote oben {100.0 * los.Count(t => t.Tote.Count == 0 && t.Oben) / Math.Max(1, los.Length - mit.Length):0} %");
        if (!genau) return;
        foreach (var t in l.GroupBy(t => (t.Exp ? t.Leute + "+" + t.Traeger + " Können " : "") + string.Join("/", t.Koennen)).OrderBy(g => g.Key)) { var tl = t.Where(q => q.Los).ToArray(); aus.WriteLine($"     Team {t.Key,-8} {t.Count(),6}: los {100.0 * tl.Length / t.Count(),3:0} %, oben {100.0 * tl.Count(q => q.Oben) / Math.Max(1, tl.Length),3:0} %, Tote {100.0 * tl.Sum(q => q.Tote.Count) / Math.Max(1, tl.Sum(q => q.Leute + q.Traeger)):0.00}; {Reihe(tl.Where(q => !q.Oben).Select(q => q.Ursache), 4)}"); }
        if (Orte)
        {
            var orte = l.SelectMany(t => t.Orte).GroupBy(q => q.Key.Item2).OrderBy(q => q.Key).ToArray(); double ges = Math.Max(1e-9, orte.Sum(q => q.Sum(x => x.Value)));
            foreach (var band in orte) aus.WriteLine($"     ORT {band.Key,5} m {100 * band.Sum(x => x.Value) / ges,3:0} % | {string.Join(" ", band.GroupBy(x => x.Key.Item1).Select(x => (x.Key, W: x.Sum(y => y.Value))).OrderByDescending(x => x.W).Where(x => x.W / ges >= .005).Select(x => $"{x.Key} {100 * x.W / ges:0}"))}");
            foreach (var art in l.SelectMany(t => t.Personen).GroupBy(p => (p.Wesen, p.Stufe)).OrderBy(q => q.Key.Stufe).ThenBy(q => q.Key.Wesen)) aus.WriteLine($"     WESEN {art.Key.Stufe} {art.Key.Wesen,-11} n {art.Count(),5} oben {art.Count(p => p.Oben)} tot {art.Count(p => p.Tot)} nichtzurück {art.Count(p => p.Spaeter)}");
        }
        if (los.Any(t => !t.Oben)) aus.WriteLine($"     Umgekehrt genau: {Reihe(los.Where(t => !t.Oben).Select(t => t.Ursache + (t.Genau.Length > 0 ? " (" + t.Genau + ")" : "")), 12)}"); if (tote.Length > 0) aus.WriteLine($"     Tote genau: {Reihe(tote.Select(t => $"{t.Woran} {(t.Hinunter ? "hinunter" : "hinauf")} {t.Wo}"), 10)}");
    }

    /// <summary>Zeigt einzelne Touren Schritt für Schritt. Mit --suche nur solche, in deren Verlauf das Wort vorkommt.</summary>
    public static void Spur(string name, int nr, string suche, int hoechstens, TextWriter aus)
    {
        using var haupt = Haupt(); var b = Messberge.Alle(name).First(); int n = 0; if (Environment.GetEnvironmentVariable("ART") is { Length: > 0 } art) b = b with { Art = art };          // ART=waghalsig: wie in der Tafel
        for (int i = nr; n < hoechstens && i < nr + 5000; i++) { var k = Vergleich.FuerBlatt(haupt, Blattregal.Von(haupt).Hole(b.Karte), b.Jahr, 9000 + (b.Expedition is null ? i / 50 : i)); Probekarte(k.Gelaende!, b.Route); var t = new StringWriter(); var a = b.Expedition is null ? Eine(haupt, k, b, b.Route, i, t) : Expedition(haupt, k, b, b.Route, i, k.Gelaende!.Z[k.Gelaende.Route(b.Route)!.Felder[^1]] >= 8000, t); t.WriteLine($"oben {a.Oben}, {a.Ganz:0.0} h, Tote {string.Join(", ", a.Tote)}, Grund {a.Ursache} {a.Genau}"); if (suche.Length > 0 && !t.ToString().Contains(suche)) continue; n++; aus.WriteLine(t); }
    }
    /// <summary>Was der Leiter an Plätzen sieht und welche Lager er daraus macht.</summary>
    public static void Plan(string name, TextWriter aus)
    {
        using var haupt = Haupt();
        foreach (var b in Messberge.Alle(name).Where(b => b.Expedition is not null))
        {
            var alle = (BindingFlags)(-1); var k = Vergleich.FuerBlatt(haupt, Blattregal.Von(haupt).Hole(b.Karte), b.Jahr, 9000); var g = k.Gelaende!; var linie = Linie.Aus(g.Route(b.Route)!); var weg = linie.Weg(g, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht); var tag = new DateOnly(b.Jahr, b.Monate.Von, 25);
            var karte = (Expeditionskarte)typeof(Spielkern).GetMethod("Karte", alle)!.Invoke(k, new object?[] { weg, null, linie, (b.Teams[0].Koennen[0], b.Teams[0].Koennen[0], b.Teams[0].Koennen[0]) })!; var w = new Zufall("plan"); var l = Leute(haupt, b.Wer, Enumerable.Repeat(b.Teams[0].Koennen[0], b.Expedition![0].Kletterer).ToArray(), 0, w, b.Jahr);
            var chef = k.Mitglied(Leihe(k, l[0], tag, g.Z[linie.Start], w).Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teile), 6); Func<int, bool> sicher = _ => true; if (chef.Karte is { } ka) { var bild = k.Linienplaner.Bild.Lies(ka, MountainMaster.Kern.Linien.Plankopf.Von(chef.Wer, k.Eigenschaften), Wetter.TagNr(tag)); sicher = f => !bild.Grau[f] && bild.Gefahr[f] <= k.Linienplaner.Regeln.GefahrRuhigBis; aus.WriteLine($"== {b.Name}, ruhig bis {k.Linienplaner.Regeln.GefahrRuhigBis}"); var p = karte.Profil(5, tag, b.Jahr < 1978, sicher, _ => false, traegt: (_, _, _, _) => true); int vor = 0; for (int i = 0; i < p.Plaetze.Count; i++) { var x = p.Plaetze[i]; if (x.Hoehe - vor < 60 && i > 0 && !x.Sicher) continue; vor = (int)x.Hoehe; aus.WriteLine($"  {i,3} {x.Hoehe:0} m Wert {x.Wert} sicher {x.Sicher} Stufe {x.StufeMoeglich} grau {bild.Grau[x.Feld]} Gefahr {bild.Gefahr[x.Feld]:0.0} (Lawine {g.StufeLawine[x.Feld]} Stein {g.StufeStein[x.Feld]} Serac {g.StufeSerac[x.Feld]}) von unten {p.MitLast(0, i):0.0} h, Gipfel und zurück {p.GipfelUndZurueck(i):0.0} h"); } }
        }
    }
    private static Kletterer Leihe(Spielkern k, Kletterer q, DateOnly tag, double basis, Zufall w) { typeof(Kartei).GetMethod("Leihe", (BindingFlags)(-1))!.Invoke(k.Kartei, new object[] { q }); k.Koerperregeln.BeginneTour(k.Koerper(q.Nummer), w, tag, basis); return q; }
    /// <summary>Stelle für Stelle, wie sie gehen, wie lange es dauert und was es kostet, ausgeruht und bei gutem Wetter.</summary>
    private static Action<Spielkern, Expedition, DateOnly>? Nachsehen;
    /// <summary>Punkt 20: Je Etappe die Schätzung des Leiters neben der Zeit, die genau die zwei Langsamsten des Teams Stelle für Stelle brauchen.</summary>
    public static void Schaetzung(string name, TextWriter aus)
    {
        using var haupt = Haupt(); var b = Messberge.Alle(name).First(); var k = Vergleich.FuerBlatt(haupt, Blattregal.Von(haupt).Hole(b.Karte), b.Jahr, 9000);
        foreach (int stufe in new[] { 4, 6, 8, 10 })
        {
            Environment.SetEnvironmentVariable("SPURK", $"{stufe}");
            Nachsehen = (kk, e, beginn) =>
            {
                var karte = (Expeditionskarte)e.Berg; var zeit = typeof(Expeditionskarte).GetMethod("Zeit", (System.Reflection.BindingFlags)(-1))!;
                static double Tempo(Expeditionsteilnehmer x) => 400 / (150 + 50.0 * Math.Max(1, x.M.Koerper.Koennen(Faehigkeit.Ausdauer))) * Math.Min(3, x.M.Koerper.Gehen.Zeit);
                var zwei = e.Leute.Where(x => !x.Hochtraeger).OrderByDescending(Tempo).Take(2).ToArray(); double tempo = zwei.Max(Tempo);
                for (int s = 0; s <= e.Letztes; s++)
                {
                    bool gipfel = s == e.Letztes; var tag = beginn.AddDays(gipfel ? 40 : 20); var wann = tag.ToDateTime(new TimeOnly(9, 0)); double z0 = e.Lager[s].Hoehe, z1 = gipfel ? e.Gipfelhoehe : e.Lager[s + 1].Hoehe; bool luft = e.Plan.Flaschen && z1 > 7300;
                    foreach (var x in zwei) { typeof(Koerper).GetProperty("Anpassung")!.SetValue(x.M.Koerper, kk.Koerperregeln.AngepasstBis); if (luft) x.M.Koerper.Sauerstoff.Lade(); x.M.Koerper.Flasche = luft; }
                    var wer = zwei.Select(x => x.M).ToList();
                    int fest = (int)typeof(Expedition).GetProperty("Fest", (System.Reflection.BindingFlags)(-1))!.GetValue(e)!; foreach (bool seil in gipfel ? new[] { false, true } : new[] { s < fest })
                    {
                        karte.SeileZumGipfel(gipfel && seil); var et = karte.Etappe(s, tag, luft); double auf = 0, ab = 0; int n = karte.Lager[s + 1] - karte.Lager[s], nicht = 0;
                        for (int i = karte.Lager[s]; i < karte.Lager[s + 1]; i++)
                        {
                            var st = karte.Hinauf.Stellen[i]; var zurueck = karte.Hinunter.Stellen[karte.Hinunter.Stellen.Count - 1 - i];
                            object?[] p1 = { wer, st, wann, false, seil, null }, p2 = { wer, zurueck, wann, true, seil, null };
                            auf += (double)zeit.Invoke(karte, p1)!; ab += (double)zeit.Invoke(karte, p2)!; if (!(seil && st.Klettern) && p1[5] is null) nicht++;
                        }
                        karte.SeileZumGipfel(false);
                        aus.WriteLine($"SCHAETZUNG {b.Name,-8} K{stufe,-2} {(gipfel ? "Gipfel " : $"Etappe {s}")} {z0,5:0} bis {z1,5:0} m {(gipfel ? seil ? "mit Seil " : "ohne Seil" : "         ")}{(luft ? " Flasche" : "        ")} | Leiter {et.Auf(tempo),5:0.0} hin {et.Ab(tempo),5:0.0} zurück | selbst {auf,5:0.0} hin {ab,5:0.0} zurück | Stellen {n}, für sie nicht gangbar {nicht}");
                    }
                }
            };
            var w = new Zufall($"berge|{b.Name}|1");
            Expedition(haupt, k, b, b.Route, 1, k.Gelaende!.Z[k.Gelaende.Route(b.Route)!.Felder[^1]] >= 8000, null);
        }
        Nachsehen = null; Environment.SetEnvironmentVariable("SPURK", null);
    }
    /// <summary>Punkt 21: Der schnelle Zug ab einem Lager zum Gipfel und zurück, mit zwei ausgeruhten, angepassten Leuten ohne Flasche, neben dem üblichen Weg. "ab" ist die Höhe des Lagers, 0 heißt vom Anfang der Route.</summary>
    public static void Schnellmessung(string name, double ab, int jahr, int leute, TextWriter aus)
    {
        using var haupt = Haupt(); var b = Messberge.Alle(name).First(); if (jahr > 0) b = b with { Jahr = jahr }; var k = Vergleich.FuerBlatt(haupt, Blattregal.Von(haupt).Hole(b.Karte), b.Jahr, 9000);
        b = b with { Expedition = new[] { (leute, 0) } };
        foreach (int stufe in new[] { 4, 5, 6, 7, 8, 9, 10 })
        {
            Environment.SetEnvironmentVariable("SPURK", $"{stufe}");
            Nachsehen = (kk, e, beginn) =>
            {
                var karte = (Expeditionskarte)e.Berg; var t = e.Leute.ToList(); var wer = t.Select(x => x.M).ToArray(); var tag = beginn.AddDays(30);
                foreach (var x in t) { for (int f = 0; f < 10; f++) x.M.Wer[(Faehigkeit)f] = stufe; typeof(Koerper).GetProperty("Anpassung")!.SetValue(x.M.Koerper, kk.Koerperregeln.AngepasstBis); typeof(Koerper).GetProperty("Energie")!.SetValue(x.M.Koerper, x.M.Koerper.Obergrenze); x.M.Koerper.Flasche = false; }
                int ziel = 0; for (int i = 1; i < karte.Hinauf.Stellen.Count; i++) if (ab > 0 && Math.Abs(karte.Hoehe(karte.Hinauf.Stellen[i].FeldVon) - ab) < Math.Abs(karte.Hoehe(karte.Hinauf.Stellen[ziel].FeldVon) - ab)) ziel = i;
                karte.Setze(ziel > 0 ? new[] { ziel } : Array.Empty<int>()); double tempo = wer.Max(m => 400 / (150 + 50.0 * Math.Max(1, m.Koerper.Koennen(Faehigkeit.Ausdauer))));
                var sonst = karte.Etappe(99, tag, false); var zug = karte.Schnellzug(99, wer, tag, 2, false);
                if (zug is not { } z) { aus.WriteLine($"SCHNELL {name,-10} K{stufe,-2} ab {karte.Hoehe(karte.Hinauf.Stellen[ziel].FeldVon):0} m {b.Jahr} zu {leute}: kommt so nicht durch | üblich {sonst.Auf(tempo):0.0} h hinauf, {sonst.Ab(tempo):0.0} h zurück"); return; }
                double braucht = z.Zug.Kraft.Max(), voll = wer.Min(m => m.Koerper.Obergrenze); bool traut = typeof(Expedition).GetMethod("SchnellerZug", (System.Reflection.BindingFlags)(-1))!.Invoke(e, new object[] { t, sonst, false }) is not null;
                var frei = z.Zug.Hin.Where(a => a.Stelle.Klettern).ToArray(); string seil = frei.Length == 0 ? "nur Gehen" : $"ohne Seil {100 * frei.Count(a => a.Seil == Seilart.OhneSeil) / frei.Length} %, gleichzeitig {100 * frei.Count(a => a.Seil == Seilart.Gleichzeitig) / frei.Length} %";
                aus.WriteLine($"SCHNELL {name,-10} K{stufe,-2} ab {karte.Hoehe(karte.Hinauf.Stellen[ziel].FeldVon):0} m {b.Jahr} zu {leute}: {z.Blick.Stunden,5:0.0} h hinauf, {z.Blick.StundenHinunter,5:0.0} h zurück, Kraft {braucht,4:0} von {voll:0}, Unfall {100 * z.Blick.Chance,4:0.0} %, {seil}, {(traut ? "sie tun es" : "sie lassen es")} | üblich {sonst.Auf(tempo),5:0.0} h hinauf, {sonst.Ab(tempo),5:0.0} h zurück, Unfall {100 * sonst.Chance,4:0.0} %");
            };
            Expedition(haupt, k, b, b.Route, 1, false, null);
        }
        Nachsehen = null; Environment.SetEnvironmentVariable("SPURK", null);
    }
    public static void Zeiten(string name, TextWriter aus)
    {
        using var haupt = Haupt(); var b = Messberge.Alle(name).First(); var k = Vergleich.FuerBlatt(haupt, Blattregal.Von(haupt).Hole(b.Karte), b.Jahr, 9000); var g = k.Gelaende!; Probekarte(g, b.Route); var w = new Zufall($"berge|{b.Name}|0"); var tag = new DateOnly(b.Jahr, b.Monate.Von, 15); var V = k.Vorausschau;
        foreach (var team in b.Teams)
        {
            var t = Vergleich.BeginneFern(k, Leute(haupt, b.Wer, team.Koennen, 0, w, b.Jahr), g.Route(b.Route)!, tag, Zielgewicht.Normal, w); var gr = t.Gruppen[0]; var leute = gr.Leute.Take(3).ToArray(); if (b.Expedition is not null) foreach (var l in leute) typeof(Koerper).GetProperty("Anpassung")!.GetSetMethod(true)!.Invoke(l.Koerper, new object[] { 6900.0 }); aus.WriteLine($"== {b.Name} {string.Join("/", team.Koennen)}, Last {string.Join("/", leute.Select(l => $"{l.Geher.LastKg:0}"))} kg");
            foreach (var (weg, ab) in new[] { (gr.Auf, false), (gr.Ab, true) })
            {
                double h = 0, e = 0, nur = 0; var wann = tag.ToDateTime(new TimeOnly(7, 0)); var arten = new Dictionary<string, (double M, double H, double E)>();
                foreach (var st in weg.Stellen)
                {
                    if (V.Stelle(leute, st, Technik.Ueblich, wann, ab, null, gr.Nachziehen, false) is not { } x) { aus.WriteLine($"   {g.Z[st.FeldVon]:0} m geht nicht"); continue; }
                    string art = !st.Klettern ? "gehen" : x.Abseilen ? "abseilen" : x.Wie.AmFixseil ? "Fixseil" : x.Wie.MitHaken ? "Haken" : x.Wie.Seil.ToString(); h += x.Stunden; e += x.Energie[0]; nur += st.Minuten / 60; var a = arten.GetValueOrDefault(art); arten[art] = (a.M + st.LaengeM, a.H + x.Stunden, a.E + x.Energie[0]);
                    if (ReferenceEquals(team, b.Teams[0])) aus.WriteLine($"   {(ab ? "ab " : "auf")} {g.Z[st.FeldVon],5:0} m Feld {st.FeldVon,7} {st.Hoehenmeter,5:0} hm {st.LaengeM,5:0} m Wert {st.Wert} {g.Bausteine[g.Baustein[st.FeldVon]],-26} {art,-12} {x.Stunden * 60,5:0} min (Plan {st.Minuten,4:0}) En {x.Energie[0],4:0.0} Summe {x.Summe[0],4:0.0} Sturz {x.Sturz * 100:0.000} % sonst {x.Draussen * 100:0.000} %");
                }
                aus.WriteLine($"  {(ab ? "hinunter" : "hinauf")}: {h:0.0} h (Plan {nur:0.0}), Energie {e:0}; " + string.Join(", ", arten.Select(a => $"{a.Key} {a.Value.M:0} m {a.Value.H:0.0} h {a.Value.E:0} En")));
            }
            Vergleich.BeendeFern(k, gr.Leute.Select(l => l.Wer).ToArray());
        }
    }
    public static void Lauf(string nur, int zahl, int expeditionen, bool genau, TextWriter aus, int ab = 0)
    {
        using var haupt = Haupt();
        foreach (var b0 in Messberge.Alle(nur)) { var b = ImJahr > 0 ? b0 with { Jahr = ImJahr } : b0; var uhr = Stopwatch.StartNew(); var l = Miss(haupt, b, b.Expedition is null ? zahl : expeditionen, ab: ab); Zeige(b, l, uhr.Elapsed.TotalSeconds, aus, genau); aus.Flush(); GC.Collect(); }
    }
}
