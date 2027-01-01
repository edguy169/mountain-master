using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests;

namespace Red5F;

/// <summary>Stellt Funde nach, so wie ein Spieler klickt.</summary>
public static class Repro
{
    private static void Lade(GanzeTour t) => typeof(GanzeTour).GetMethod("Lade", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(t, null);
    private static string Hier(GanzeTour t) => t.Drueber ?? t.Seite;

    public static GanzeTour BisAusgangspunkt(int nr, bool gewuerfelt)
    {
        var t = new GanzeTour(nr);
        t.Klick("neue_tour"); if (gewuerfelt) t.Klick("wuerfeln"); t.Klick("weiter"); t.Klick("team_wuerfeln"); t.Klick("weiter"); t.Klick("los");
        if (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0));
        return t;
    }

    public static void Route(int saaten, int zeigen)
    {
        int versucht = 0;
        for (int nr = 1; nr <= saaten && versucht < zeigen; nr++)
        {
            foreach (bool laden in new[] { false, true })
            {
                string wo = "Start"; GanzeTour t = null;
                try
                {
                    t = BisAusgangspunkt(nr, nr % 2 == 0);
                    if (Hier(t) != Seitennamen.Expedition) { Console.WriteLine($"Saat {nr} {laden}: nicht am Ausgangspunkt, {Hier(t)}"); break; }
                    var x = t.Werte["jetzt"]!.AsArray().FirstOrDefault(j => j!.ToJsonString().Contains("Change the route"));
                    if (x is null) { Console.WriteLine($"Saat {nr} {laden}: kein Knopf"); break; }
                    if (laden) Lade(t);
                    x = t.Werte["jetzt"]!.AsArray().First(j => j!.ToJsonString().Contains("Change the route"));
                    int k = x!["knoepfe"]!.AsArray().Select((n, i) => (n, i)).First(p => p.n!.ToJsonString().Contains("Change the route")).i;
                    if (Environment.GetEnvironmentVariable("DBG") != null) { var q = t.Kern.Werte.Berg3D; var g = t.Kern.Gelaende; Console.WriteLine($"  {(laden?"mit":"ohne")} Laden: Gegend {g?.Ordner} Ziel {q?.Ziel} q.Gegend {q?.Gegend} Jahr {q?.Jahr} Welt {t.Kern.Welt?.Jahr.Jahr} amZiel {g?.RoutenAmZiel(q.Ziel).Count()} kennt {g?.RoutenAmZiel(q.Ziel).Count(r => t.Kern.Welt.Jahr.Kennt(r))} darf {g?.RoutenAmZiel(q.Ziel).Count(r => t.Kern.Werte.DarfWaehlen(q.Gegend, g.Routen[r].Id))}"); }
                    wo = "Change the route"; t.Klick("jetzt", ("nr", x["nr"]!.DeepClone()), ("knopf", k));
                    if (nr == 1 && !laden) Console.WriteLine($"Seite {Hier(t)}: " + Graph.Kurz(t.Werte.ToJsonString(), 1500));
                    t.Kern.Ansicht.Oeffne(t.Kern.Werte.Berg3D); var routen = t.Kern.Ansicht.Routenseite(t.Kern.Werte.Berg3D)["routen"]?.AsArray(); if (routen is null) { Console.WriteLine($"Seite {Hier(t)} ohne Routenliste"); break; }
                    var andere = routen.Where(r => !(r!["an"]?.GetValue<bool>() ?? false)).Select(r => r!["id"]!.GetValue<string>()).ToList(); if (andere.Count == 0) { Console.WriteLine($"Saat {nr} {laden}: keine Route " + Graph.Kurz(t.Werte.ToJsonString(), 300)); continue; }
                    string alte = t.Kern.Werte.GeplanteRoute, neue = andere[nr % andere.Count]; if (Environment.GetEnvironmentVariable("DANACH") != null) Console.WriteLine($"Saat {nr} {laden}: alt {alte}, gewählt {neue}"); wo = "waehlen"; t.Klick("waehlen", ("id", andere[nr % andere.Count]));
                    wo = "planen"; t.Klick("planen");
                    if (Hier(t) != Seitennamen.Packliste) { Console.WriteLine($"Saat {nr} {(laden ? "mit Laden " : "ohne Laden")}: nach planen Seite {Hier(t)} " + Graph.Kurz(t.Werte.ToJsonString(), 300)); continue; }
                    if (!laden) versucht++;
                    wo = "los";
                    try { t.Klick("los"); }
                    catch (Exception e) when (laden && Environment.GetEnvironmentVariable("DANACH") != null)
                    {
                        Console.WriteLine($"Saat {nr}: erster Klick auf los: {Graph.Kurz(e.Message, 160)}");
                        foreach (var (seite, art) in new[] { ("los", "los"), ("zurueck", "zurueck"), ("los", "los") })
                            try { t.Klick(art); Console.WriteLine($"   danach {art}: Seite {Hier(t)} {Graph.Kurz(t.Werte["jetzt"]?.ToJsonString() ?? "", 400)}"); }
                            catch (Exception e2) { Console.WriteLine($"   danach {art} auf {Hier(t)}: {Graph.Kurz(e2.Message, 160)}"); }
                        var g0 = t.Kern.Bergtour?.Gruppen.FirstOrDefault(); Console.WriteLine($"   Stand im Kern: Weg der Gruppe {g0?.Auf.Stellen.Count} Stellen, Route der Gruppe {t.Kern.Bergtour?.Verlauf.Ziellinie}, angezeigte Route {t.Kern.Werte.GeplanteRoute}, gespeichert {t.Kern.Speichere()}");
                        continue;
                    }
                    var gr = t.Kern.Bergtour?.Gruppen.FirstOrDefault();
                    Console.WriteLine($"Saat {nr} {(laden ? "mit Laden " : "ohne Laden")}: Seite {Hier(t)}, Aufbruch {gr?.Beginn:yyyy-MM-dd HH:mm}, Uhr {gr?.Jetzt:yyyy-MM-dd HH:mm}" + (Hier(t) == Seitennamen.Packliste ? " Antworten: " + Graph.Kurz(t.Werte.ToJsonString(), 200) : ""));
                }
                catch (Exception e)
                {
                    var i = e; while (i.InnerException != null) i = i.InnerException;
                    Console.WriteLine($"Saat {nr} {(laden ? "mit Laden " : "ohne Laden")}: FEHLER bei {wo}: {i.GetType().Name}: {Graph.Kurz(i.Message, 300)} | {Graph.Kurz(string.Join(" / ", (i.StackTrace ?? "").Split('\n').Take(5)), 600)}");
                }
                finally { t?.Dispose(); }
            }
        }
        Console.WriteLine($"versucht {versucht}");
    }

    private static bool FrageOffen(Spielkern k) => k.Bergtour is { } b && b.Gruppen.Any(g => new[] { "FrageOffen", "NotfrageOffen" }.Any(n => (bool)((g.GetType().GetField(n, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)?.GetValue(g)) ?? g.GetType().GetProperty(n, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).GetValue(g))));
    private static int Pos(Spielkern k) => k.Wuerfel.Zustand.Pos;

    private static List<string> Spiele(int nr, int laden, out string info)
    {
        var verlauf = new List<string>(); info = ""; using var t = BisAusgangspunkt(nr, true); var r = new Random(nr);
        bool geladen = false;
        for (int i = 0; i < 400 && Hier(t) != Seitennamen.Bericht; i++)
        {
            if (!geladen && laden > 0 && t.Kern.Bergtour?.Frage != null) { int a = Pos(t.Kern); Lade(t); geladen = true; info = $"geladen bei Schritt {i} auf {Hier(t)}, Würfelstelle {a} -> {Pos(t.Kern)}"; for (int m = 1; m < laden; m++) { int b = Pos(t.Kern); Lade(t); info += $" -> {Pos(t.Kern)}"; } }
            switch (Hier(t))
            {
                case Seitennamen.AmBerg: { var w = t.Werte["wahl"]!.AsArray().Where(x => x!["geht"]!.GetValue<bool>()).ToList(); if (w.Count == 0) return verlauf; t.Klick("wahl", ("nr", w[r.Next(w.Count)]!["nr"]!.DeepClone())); break; }
                case Seitennamen.Frage: t.Klick("antwort", ("nr", 0)); break;
                case Seitennamen.Expedition:
                    var j = t.Werte["jetzt"]!.AsArray(); if (j.Count == 0) return verlauf; var kn = j[0]!["knoepfe"]!.AsArray(); if (kn.Count == 0) return verlauf; t.Klick("jetzt", ("nr", j[0]!["nr"]!.DeepClone()), ("knopf", 0)); break;
                default: return verlauf;
            }
            if (Environment.GetEnvironmentVariable("DBG") != null && i < 12) Console.WriteLine($"  {i} {Hier(t)} offen={FrageOffen(t.Kern)} frage={t.Kern.Bergtour?.Frage != null} pos={Pos(t.Kern)}");
            var w2 = (JsonObject)t.Werte.DeepClone(); var z = t.Kern.Bergtour is { } bt ? $"{bt.Gruppen[0].Jetzt:dd.MM HH:mm} Stelle {bt.Gruppen[0].Stelle} Energie {string.Join("/", bt.Gruppen[0].Leute.Select(l => l.Koerper.Tot ? "tot" : l.Koerper.Energie.ToString("0.0")))}" : "";
            verlauf.Add(Hier(t) + " | " + z + " | " + w2.ToJsonString());
        }
        return verlauf;
    }

    public static void Wuerfeln(int saaten, int zeigen)
    {
        int gefunden = 0, versucht = 0, pos = 0;
        for (int nr = 1; nr <= saaten && gefunden < zeigen; nr++)
        {
            try
            {
                var a = Spiele(nr, 0, out _); var b = Spiele(nr, 1, out var info); if (info == "") continue; versucht++;
                int i = 0; while (i < Math.Min(a.Count, b.Count) && a[i] == b[i]) i++;
                if (i == a.Count && i == b.Count) { Console.WriteLine($"Saat {nr}: {info}; Verlauf gleich ({a.Count} Schritte)"); continue; }
                gefunden++;
                string K(List<string> l, int x) => x < l.Count ? Graph.Kurz(l[x], 200) : "(Ende)";
                Console.WriteLine($"Saat {nr}: {info}; erster Unterschied bei Schritt {i} von {a.Count}/{b.Count}\n  ohne Laden: {K(a, i)}\n  mit Laden:  {K(b, i)}\n  Ende ohne Laden: {K(a, a.Count - 1)}\n  Ende mit Laden:  {K(b, b.Count - 1)}");
                Spiele(nr, 4, out var viermal); Console.WriteLine($"  viermal hintereinander geladen: {viermal}");
            }
            catch (Exception e) { var x = e; while (x.InnerException != null) x = x.InnerException; Console.WriteLine($"Saat {nr}: FEHLER {Graph.Kurz(x.Message, 400)}"); }
        }
        Console.WriteLine($"mit offener Frage geladen: {versucht} Spiele, anderer Verlauf: {gefunden}");
    }

    public static void Szene(int nr)
    {
        int schritt = 0; var ziel = Laeufe.Neu(2);
        Laeufe.Szenen(nr, (k, wo) =>
        {
            schritt++; var j1 = System.Text.Json.JsonSerializer.Serialize(k.Speicherstand()); ziel.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Spielstand>(j1)); var j2 = System.Text.Json.JsonSerializer.Serialize(ziel.Speicherstand());
            if (j1 == j2) return; string F(Spielkern x) => x.Bergtour is { } b ? $"Frage {(b.Frage is null ? "keine" : "da")}, Gruppen " + string.Join(" ", b.Gruppen.Select(g => $"[{g.Stand} Stelle {g.Stelle} frageOffen {FlaggeVon(g, "FrageOffen")} notOffen {FlaggeVon(g, "NotfrageOffen")} {g.Jetzt:dd.MM HH:mm}]")) : "keine Tour";
            Console.WriteLine($"Halt {schritt} {wo}: vorher {F(k)} Würfel {k.Wuerfel.Zustand.Pos}\n            nachher {F(ziel)} Würfel {ziel.Wuerfel.Zustand.Pos}");
        });
    }
    private static object FlaggeVon(object g, string n) => g.GetType().GetField(n, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)?.GetValue(g);

    public static void Knopf(int nr)
    {
        int schritt = 0; var ziel = Laeufe.Neu(2); int gemeldet = 0;
        Laeufe.Knoepfe(nr, nr % 4 == 3 ? null : nr % 3, (k, wo) =>
        {
            schritt++; if (gemeldet >= 2) return; var j1 = System.Text.Json.JsonSerializer.Serialize(k.Speicherstand()); ziel.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Spielstand>(j1)); var j2 = System.Text.Json.JsonSerializer.Serialize(ziel.Speicherstand());
            if (j1 == j2) return; gemeldet++;
            foreach (var j in new[] { j1, j2 }) { var o = JsonNode.Parse(j)!.AsObject(); Console.WriteLine($"Halt {schritt} {wo}: " + string.Join(" ", System.Text.RegularExpressions.Regex.Matches(j, "\"(seite|ueber|Frage|Packt|Laeuft|Unterwegs|Expedition|Erkundet)\":(\"[^\"]*\"|[a-z]+)").Select(m => m.Value))); }
        });
    }
    private static string Finde(JsonNode n, string key)
    {
        if (n is JsonObject o) { if (o.ContainsKey(key)) return new JsonObject(o.Where(p => p.Key is "seite" or "ueber" or "werte").Select(p => KeyValuePair.Create(p.Key, p.Value?.DeepClone()))).ToJsonString(); foreach (var p in o) if (p.Value != null && Finde(p.Value, key) is { } s) return s; }
        if (n is JsonArray a) foreach (var x in a) if (x != null && Finde(x, key) is { } s) return s; return null;
    }

    public static void Tote(int bis)
    {
        int gemeldet = 0;
        for (int nr = 0; nr < bis && gemeldet < 8; nr++)
        {
            string vorherWo = "";
            try
            {
                Laeufe.Expedition(nr, (k, wo) =>
                {
                    var x = k.Expedition; if (x is null) { vorherWo = wo; return; }
                    var f = x.GetType().GetField("_tote", BindingFlags.NonPublic | BindingFlags.Instance); var l = (System.Collections.ICollection)f.GetValue(x);
                    if (l.Count > 0 && gemeldet < 8) { gemeldet++; Console.WriteLine($"Spiel {nr}: {wo} (davor {vorherWo}): {l.Count} unbetrauert, Stand {x.Stand}, Tag {x.Heute}, Ende-Frage lager={x.LagerFrage != null} allein={x.AlleinFrage} sturm={x.Sturmfrage != null}"); }
                    vorherWo = wo;
                });
            }
            catch (Exception e) { Console.WriteLine($"Spiel {nr}: {Graph.Kurz(e.Message, 200)}"); }
        }
    }

    public static void Rast()
    {
        var k = Laeufe.Neu(1); k.Betrete(Ort.Eiger); k.BaueWelt(1970, 1); var r = k.Koerperregeln;
        var wer = k.Zufallsteam("ROUTE_JUNGFRAU_GUGGI_ROUTE", 2, 1970, (Vorlagenstufe)6)[0]; int n = wer.Nummer;
        var luft = new Umgebung(new DateOnly(1970, 7, 1), 2000, 0, 0);
        foreach (int h in new[] { 1, 2, 3, 4, 6 })
        {
            var a = k.Koerper(n); Console.WriteLine($"{h} h am Stueck: PauseBringt={r.PauseBringt(a, h, luft, false, 0):F2}; die {h}. Stunde allein={r.PauseBringt(a, 1, luft, false, h - 1):F2}");
        }
        var x = k.Koerper(n); r.Raste(x, 3, new Rastplatz(Platzart.OhneSchutz), luft, k.Wuerfel);
        var stunden = typeof(Koerper).GetProperty("RastStunden", BindingFlags.Instance | BindingFlags.NonPublic);
        var y = MountainMaster.Kern.Koerper.Laden(x.Speichern(), k.Kartei[n], r);
        Console.WriteLine($"Rast gezaehlt: vor dem Speichern {stunden.GetValue(x)}, nach dem Laden {stunden.GetValue(y)}");
    }

    public static void Abfrage(int nr, int klick)
    {
        int i = 0;
        Laeufe.Haken = t =>
        {
            if (i++ != klick) return;
            var k = t.Kern; var x = k.Abenteuer;
            var stand = k.Speicherstand(); var tour = (System.Text.Json.Nodes.JsonObject)System.Text.Json.JsonSerializer.SerializeToNode(stand); Console.WriteLine($"Wahlen: {(x?.Frage is null ? "" : string.Join(", ", x.Frage.Wahlen.Select(w => w.Tat.ToString())))}, Anlass {x?.Frage?.Anlass}, gemerkter Wunsch: {System.Text.RegularExpressions.Regex.Match(tour.ToJsonString(), "\"Wunsch\":[^,}]*", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Value}");
            Console.WriteLine($"Seite {t.Drueber ?? t.Seite}, Frage {(x?.Frage is null ? "keine" : "offen")}, Tag {x?.Heute}, Wuerfel {k.Wuerfel.Zustand.Pos}, Weg ...{t.Weg[Math.Max(0, t.Weg.Length - 250)..]}");
            var ziel = Laeufe.Neu(2); ziel.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Spielstand>(System.Text.Json.JsonSerializer.Serialize(k.Speicherstand())));
            var y = ziel.Abenteuer;
            Console.WriteLine($"Nach dem Laden: Frage {(y?.Frage is null ? "keine" : "offen")}, Tag {y?.Heute}, Wuerfel {ziel.Wuerfel.Zustand.Pos}");
            Graph.Grenze = 3000;
            foreach (var u in Graph.Vergleiche(k, ziel).Where(u => u.Feld.Contains("Abenteuer") || u.Feld.Contains("Gruppe") || u.Feld.Contains("Zufall") || u.Feld.Contains("Koerper") || u.Feld.Contains("Lager")).Take(40))
                Console.WriteLine($"  {u.Feld}: {Graph.Kurz(u.Pfad, 90)}: {Graph.Kurz(u.Vorher, 90)} -> {Graph.Kurz(u.Nachher, 90)}");
        };
        try { Laeufe.Abenteuer(nr, null, (_, _) => { if (i > klick) throw new OperationCanceledException(); }); } catch (OperationCanceledException) { }
    }

    public static void Klickvergleich(int nr, int klick)
    {
        int i = 0;
        Laeufe.Haken = t =>
        {
            if (i++ != klick) return;
            var k = t.Kern; Console.WriteLine($"Seite {t.Drueber ?? t.Seite}, Weg ...{t.Weg[Math.Max(0, t.Weg.Length - 250)..]}");
            var ziel = Laeufe.Neu(2); ziel.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Spielstand>(System.Text.Json.JsonSerializer.Serialize(k.Speicherstand())));
            Graph.Grenze = 3000;
            foreach (var u in Graph.Vergleiche(k, ziel)) Console.WriteLine($"  {u.Feld}: {Graph.Kurz(u.Pfad, 90)}: {Graph.Kurz(u.Vorher, 90)} -> {Graph.Kurz(u.Nachher, 90)}");
        };
        try { Laeufe.Knoepfe(nr, nr % 4 == 3 ? null : nr % 4, (_, _) => { if (i > klick) throw new OperationCanceledException(); }); } catch (OperationCanceledException) { }
    }

    public static void Berichtfrei(int nr, int klick)
    {
        int i = 0; var lade = typeof(MountainMaster.Tests.GanzeTour).GetMethod("Lade", BindingFlags.NonPublic | BindingFlags.Instance);
        static string Zustand(MountainMaster.Kern.Spielkern k)
        {
            var z = k.Werte.GetType().GetField("_z", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(k.Werte);
            object G(object o, string n) => o?.GetType().GetProperty(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(o) ?? o?.GetType().GetField(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(o);
            var st = k.Werte.GetType().GetField("_t", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(k.Werte); var gw = G(G(z, "Linien"), "Gewaehlt"); return $"Ziel.Frei={G(z, "Frei")}, Gewaehlt.Umgeht='{G(gw, "Umgeht")}', Bericht da={G(st, "Bericht") is not null}, Laeuft={G(st, "Laeuft")}, Karte={k.Gelaende?.Ordner}, Gebiet={G(z, "Gebiet")}";
        }
        Laeufe.Haken = t =>
        {
            if (i++ != klick) return;
            Console.WriteLine($"Seite {t.Drueber ?? t.Seite}: Titel '{t.Werte["titel"]}', {Zustand(t.Kern)}, Weg hat ziel_frei: {t.Weg.Contains("\"frei\"")}");
            try { lade.Invoke(t, null); } catch (Exception e) { Console.WriteLine("beim Laden: " + e.InnerException.Message[..100]); }
            Console.WriteLine($"nach dem Laden: Titel '{t.Werte["titel"]}', {Zustand(t.Kern)}");
            throw new OperationCanceledException();
        };
        try { Laeufe.Knoepfe(nr, nr % 4 == 3 ? null : nr % 4, (_, _) => { }); } catch (OperationCanceledException) { }
    }
    public static void Nachlauf(int nr, int ladeklick, int zielklick)
    {
        var lade = typeof(MountainMaster.Tests.GanzeTour).GetMethod("Lade", BindingFlags.NonPublic | BindingFlags.Instance);
        foreach (bool mitLaden in new[] { false, true })
        {
            int i = 0;
            Laeufe.Haken = t =>
            {
                if (mitLaden && i == ladeklick) lade.Invoke(t, null);
                if (i >= ladeklick && i <= zielklick) Console.WriteLine($"{(mitLaden ? "mit Laden " : "ohne Laden")} Klick {i} {t.Drueber ?? t.Seite}: {t.Werte["titel"]} | Wege: {string.Join(", ", (t.Werte["wahl"] as System.Text.Json.Nodes.JsonArray)?.Select(x => x["name"] + " " + x["zeit"]) ?? Array.Empty<string>())}");
                if (i++ >= zielklick) throw new OperationCanceledException();
            };
            try { Laeufe.Knoepfe(nr, nr % 4 == 3 ? null : nr % 4, (_, _) => { }); } catch (OperationCanceledException) { }
        }
    }
    /// <summary>Nur bei den genannten Klicks laden und schauen, was bei Zielklick dasteht.</summary>
    public static void Ladebei(int nr, int zielklick, string klicks)
    {
        var lade = typeof(MountainMaster.Tests.GanzeTour).GetMethod("Lade", BindingFlags.NonPublic | BindingFlags.Instance);
        var bei = klicks == "liste" ? new HashSet<int>() : klicks.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToHashSet();
        var uhr = System.Diagnostics.Stopwatch.StartNew(); int i = 0; var da = new List<int>();
        Laeufe.Haken = t =>
        {
            if (klicks == "liste") { var r = i == 0 ? new Random(nr * 31 + 5) : Wurf; Wurf = r; if (r.Next(6) == 0 && (t.Drueber is null || t.Drueber == "frage")) { da.Add(i); lade.Invoke(t, null); } }
            else if (bei.Contains(i)) { try { lade.Invoke(t, null); } catch (Exception e) { Console.WriteLine($"Klick {i}: {e.InnerException.Message[..80]}"); } }
            if (i++ >= zielklick) { Console.WriteLine($"Klick {zielklick}: {t.Werte["titel"]}  ({uhr.Elapsed.TotalSeconds:F0} s) {string.Join(",", da)}"); throw new OperationCanceledException(); }
        };
        try { Laeufe.Knoepfe(nr, nr % 4 == 3 ? null : nr % 4, (_, _) => { }); } catch (OperationCanceledException) { }
    }
    private static Random Wurf;
    public static void Spur(int nr, int ladeklick, int zielklick)
    {
        var lade = typeof(MountainMaster.Tests.GanzeTour).GetMethod("Lade", BindingFlags.NonPublic | BindingFlags.Instance);
        foreach (bool mitLaden in new[] { false, true })
        {
            int i = 0;
            Laeufe.Haken = t =>
            {
                if (mitLaden && i == ladeklick) lade.Invoke(t, null);
                if (i >= ladeklick && i <= zielklick)
                {
                    var k = t.Kern; var x = k.Expedition; var w = k.Wuerfel.Zustand;
                    var z = x is null ? "" : $"{x.Heute:dd.MM} " + string.Join(" ", x.Leute.Select(l => $"[{l.Nummer}:w{l.Wo} e{l.M.Koerper.Energie:F2} {l.Heute}]")) + " lager " + string.Join(",", x.Lager.Select(a => $"{a.Weg:F2}/{a.Rationen:F1}/{a.Flaschen:F1}/{a.MaterialKg:F0}"));
                    var b = k.Bergtour; var g = b is null ? "" : string.Join(" ", b.Gruppen.Select(q => $"G(s{q.Stelle} {q.Jetzt:HH:mm} {q.Stand} " + string.Join(",", q.Leute.Select(l => $"{l.Nummer}:{l.Koerper.Energie:F2}")) + ")"));
                    Console.WriteLine($"{(mitLaden ? "B" : "A")} {i} {w.Pos} {t.Drueber ?? t.Seite} {t.Weg[Math.Max(0, t.Weg.Length - 30)..]} | {z} {g}");
                }
                if (i++ >= zielklick) throw new OperationCanceledException();
            };
            try { Laeufe.Knoepfe(nr, nr % 4 == 3 ? null : nr % 4, (_, _) => { }); } catch (OperationCanceledException) { }
        }
    }
    public static void Fuehrung(int bis)
    {
        int halte = 0, mitLeiter = 0, nachLaden = 0, faelle = 0, anders = 0; string beispiel = null; var ziel = Laeufe.Neu(2); var uhr = System.Diagnostics.Stopwatch.StartNew();
        for (int nr = 0; nr < bis && uhr.Elapsed.TotalSeconds < 700; nr++)
        {
            try
            {
                Laeufe.Expedition(nr, (k, wo) =>
                {
                    if (!wo.StartsWith("etappe") || k.Bergtour is not { } t) return; var g = t.Gruppen.FirstOrDefault(x => Leiter(x) is not null); if (g is null) return; mitLeiter++;
                    if (halte++ % 3 != 0) return;
                    ziel.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Spielstand>(System.Text.Json.JsonSerializer.Serialize(k.Speicherstand())));
                    if (ziel.Bergtour is null || ziel.Bergtour.Gruppen.All(x => Leiter(x) is null)) nachLaden++;
                    var le = Leiter(g);
                    var halten = k.Leiterregeln.GetType().GetMethod("HaeltAbsprache"); System.Reflection.MethodInfo jetzt = null;
                    foreach (var m in g.Leute)
                    {
                        jetzt ??= m.GetType().GetMethod("Jetzt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic); var person = jetzt.Invoke(m, new object[] { g.Jetzt });
                        bool freund = (double)Convert.ToDouble(person.GetType().GetMethod("Sympathie").Invoke(person, new[] { le })) >= 58;
                        foreach (double h in new[] { .5, 1.5, 3.0 })
                        {
                            bool mit = (bool)halten.Invoke(k.Leiterregeln, new object[] { person, le, m.Ziel, h, false, freund }), ohne = (bool)halten.Invoke(k.Leiterregeln, new object[] { person, null, m.Ziel, h, false, false }); faelle++;
                            if (mit != ohne) { anders++; beispiel ??= $"expedition {nr} ({wo}), Kletterer {m.Nummer}, {h} h bis Gipfel: vor dem Laden haelt er die Umkehrzeit={mit}, nach dem Laden={ohne}"; }
                        }
                    }
                });
            }
            catch (Exception e) { Console.WriteLine($"Spiel {nr}: {Graph.Kurz(e.Message, 150)}"); }
        }
        Console.WriteLine($"Haltepunkte mit Leiter {mitLeiter}, geladen {(halte + 2) / 3}, davon ohne Leiter nach dem Laden {nachLaden}; Vergleiche {faelle}, anders {anders}; {beispiel}");
        static object Leiter(object g) => g.GetType().GetProperty("Leiter").GetValue(g);
    }

    /// <summary>"erkunden": am Ausgangspunkt Erkunden drücken, mit oder ohne Laden davor. "route": andere Route suchen.</summary>
    public static void Aufbruch(string was, int saaten, int zeigen)
    {
        int gefunden = 0, versucht = 0;
        for (int nr = 1; nr <= saaten && gefunden < zeigen; nr++)
        {
            foreach (bool laden in new[] { false, true })
            {
                string wo = "Start"; GanzeTour t = null;
                try
                {
                    t = BisAusgangspunkt(nr, true);
                    if (Hier(t) != Seitennamen.Expedition) { Console.WriteLine($"Saat {nr} {laden}: nicht am Ausgangspunkt, {Hier(t)}"); break; }
                    var j = t.Werte["jetzt"]!.AsArray();
                    (int nr, int k)? ziel = null;
                    foreach (var x in j) { var kn = x!["knoepfe"]!.AsArray(); for (int k = 0; k < kn.Count; k++) { var s = kn[k]!.ToJsonString(); if (s.Contains(was, StringComparison.OrdinalIgnoreCase)) ziel = (x["nr"]!.GetValue<int>(), k); } }
                    if (ziel is null) { break; }
                    if (!laden) versucht++;
                    if (laden) Lade(t);
                    wo = "Knopf"; t.Klick("jetzt", ("nr", ziel.Value.nr), ("knopf", ziel.Value.k));
                    var r = new Random(nr);
                    for (int i = 0; i < 300; i++)
                    {
                        wo = $"Klick {i} auf {Hier(t)}";
                        if (Hier(t) == Seitennamen.AmBerg) { var w = t.Werte["wahl"]!.AsArray().Where(x => x!["geht"]!.GetValue<bool>()).ToList(); t.Klick("wahl", ("nr", w[0]!["nr"]!.DeepClone())); }
                        else if (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0));
                        else break;
                    }
                    var g = t.Kern.Werte; var gr = t.Kern.Bergtour?.Gruppen.FirstOrDefault();
                    Console.WriteLine($"Saat {nr} {(laden ? "mit Laden " : "ohne Laden")}: Seite {Hier(t)}, Aufbruch {gr?.Beginn:yyyy-MM-dd HH:mm}, Uhr {gr?.Jetzt:yyyy-MM-dd HH:mm}");
                    if (laden) gefunden++;
                }
                catch (Exception e)
                {
                    var i = e; while (i.InnerException != null) i = i.InnerException;
                    Console.WriteLine($"Saat {nr} {(laden ? "mit Laden " : "ohne Laden")}: FEHLER bei {wo}: {i.GetType().Name}: {Graph.Kurz(i.Message, 300)} | {Graph.Kurz(i.StackTrace?.Split('\n').FirstOrDefault(), 200)}"); if (laden) gefunden++;
                }
                finally { t?.Dispose(); }
            }
        }
        Console.WriteLine($"versucht {versucht}");
    }
    /// <summary>Eine Nacht mit Flasche im obersten Lager: Flaschen im Lager und am Körper vorher und nachher.</summary>
    public static void Nacht(int nr)
    {
        var I = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance; bool fertig = false;
        Laeufe.Expedition(nr, (k, wo) =>
        {
            if (fertig) return; var X = k.Expedition!; fertig = true; int i = X.Lager.Count - 1; var l = X.Lager[i];
            Laeufe.Setze(l, "Steht", true); Laeufe.Setze(l, "Flaschen", 10.0); Laeufe.Setze(l, "Rationen", 40.0);
            var wer = X.Da.Take(2).ToArray(); foreach (var x in X.Leute) if (!wer.Contains(x) && x.Wo == i) Laeufe.Setze(x, "Wo", 0);
            foreach (var x in wer) Laeufe.Setze(x, "Wo", i);
            double Alle() => X.Lager.Sum(a => a.Flaschen) + X.Leute.Sum(a => a.M.Koerper.Sauerstoff.Summe) / 16;
            var abend = X.GetType().GetMethod("Abend", I)!;
            Console.WriteLine($"Lager {i} auf {l.Hoehe:0} m, {wer.Length} Leute");
            for (int nacht = 1; nacht <= 6; nacht++)
            {
                double vor = Alle(), lv = l.Flaschen; abend.Invoke(X, new object[] { new Dictionary<int, MountainMaster.Kern.Leiten.Tagesauftrag>() });
                Console.WriteLine($"Nacht {nacht}: alles vorher {vor:0.00}, nachher {Alle():0.00}; im Lager {lv:0.00} -> {l.Flaschen:0.00}; am Körper " + string.Join(" ", wer.Select(x => $"{x.M.Koerper.Sauerstoff.Summe / 16:0.00}{(x.M.Lebt ? "" : " tot")}")));
                foreach (var x in wer) Laeufe.Setze(x, "Wo", i);
            }
        });
    }
    /// <summary>Eine Last, die nur halb ankommt: was aus dem liegen gebliebenen Essen und den Flaschen wird.</summary>
    public static void Depot(int nr)
    {
        var I = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance; bool fertig = false;
        Laeufe.Expedition(nr, (k, wo) =>
        {
            if (fertig) return; var X = k.Expedition!; fertig = true; int bis = 1; var u = X.Lager[0]; var l = X.Lager[1];
            Laeufe.Setze(l, "Steht", true); Laeufe.Setze(l, "Rationen", 0.0); Laeufe.Setze(l, "Flaschen", 0.0); Laeufe.Setze(l, "MaterialKg", 0.0); Laeufe.Setze(l, "Depot", (0.0, 0.0, 0.0));
            var bringe = X.GetType().GetMethod("Bringe", I)!;
            void Zeig(string was) => Console.WriteLine($"{was,-34} Lager 0: Essen {u.Rationen,7:0.0} Flaschen {u.Flaschen,5:0.0} Material {u.MaterialKg,7:0.0} | Lager 1: Essen {l.Rationen,5:0.0} Flaschen {l.Flaschen,4:0.0} Material {l.MaterialKg,6:0.0} Depot M {l.Depot.MaterialKg,6:0.0} E {l.Depot.Rationen,5:0.0} F {l.Depot.Flaschen,4:0.0} | Summe E {u.Rationen + l.Rationen + l.Depot.Rationen:0.00} F {u.Flaschen + l.Flaschen + l.Depot.Flaschen:0.00} M {u.MaterialKg + l.MaterialKg + l.Depot.MaterialKg:0.00}");
            Zeig("vorher");
            bringe.Invoke(X, new object[] { bis, 0.0001, 0, 60.0 }); Zeig("60 kg los, fast nichts kommt an");
            for (int v = 0; v < 20 && l.Depot.Rationen + l.Depot.MaterialKg > 0.5; v++) bringe.Invoke(X, new object[] { bis, l.Depot.Rationen * 2 + l.Depot.MaterialKg + l.Depot.Flaschen * 10, 0, 0.001 });
            Zeig("Depot geholt");
        });
    }
    /// <summary>Spiele über die Knöpfe: bei wie vielen ist festes Seil eingepackt, und wird je eines gelegt?</summary>
    public static void Seil(int sekunden)
    {
        var I = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
        object Wert(object o, string n) => o.GetType().GetProperty(n, I)?.GetValue(o) ?? o.GetType().GetField(n, I)?.GetValue(o);
        var uhr = System.Diagnostics.Stopwatch.StartNew(); int spiele = 0, mitSeil = 0, mitSeilAmBerg = 0, schritte = 0, gelegt = 0; string beispiel = null;
        for (int nr = 0; uhr.Elapsed.TotalSeconds < sekunden; nr++)
        {
            double eingepackt = 0; bool amBerg = false; var touren = new HashSet<MountainMaster.Kern.Entscheiden.Bergtour>();
            try
            {
                Laeufe.Knoepfe(nr, nr % 4 == 3 ? null : nr % 4, (k, wo) =>
                {
                    if (k.Expedition is not null) return;
                    if (k.Bergtour is { } t) { if (touren.Add(t)) { var z = Wert(k.Werte, "_z"); if (z is not null && Wert(z, "Packliste") is System.Collections.IEnumerable p) foreach (System.Collections.IEnumerable sack in p) foreach (var st in sack) if ((string)Wert(st, "Teil") == "fixseil") eingepackt = Math.Max(eingepackt, Convert.ToDouble(Wert(st, "Menge"))); } amBerg = true; }
                });
                spiele++;
            }
            catch (Exception) { }
            foreach (var t in touren) foreach (var st in t.Verlauf.Stuecke) { schritte++; if (st.FixseilGelegt > 0) gelegt++; }
            if (eingepackt > 0) { mitSeil++; if (amBerg) mitSeilAmBerg++; beispiel ??= $"Spiel {nr}: {eingepackt} Stück eingepackt"; }
        }
        Console.WriteLine($"{spiele} Spiele, {mitSeil} Touren mit festem Seil im Rucksack ({beispiel}), {schritte} Stücke Weg, davon mit gelegtem Seil: {gelegt}");
    }
    /// <summary>"Ein Lager weniger": was aus den Vorräten des gestrichenen Lagers wird.</summary>
    public static void Lagerweg(int nr)
    {
        var I = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance; bool fertig = false;
        Laeufe.Expedition(nr, (k, wo) =>
        {
            if (fertig) return; var X = k.Expedition!; if (X.Lager.Count < 3) return; fertig = true; var l = X.Lager[1];
            Laeufe.Setze(l, "Steht", true); Laeufe.Setze(l, "Rationen", 50.0); Laeufe.Setze(l, "Flaschen", 5.0); Laeufe.Setze(l, "MaterialKg", 80.0); Laeufe.Setze(l, "Depot", (20.0, 10.0, 2.0));
            void Zeig(string was) => Console.WriteLine($"{was}: {X.Lager.Count} Lager, Essen {X.Lager.Sum(a => a.Rationen + a.Depot.Rationen):0.0}, Flaschen {X.Lager.Sum(a => a.Flaschen + a.Depot.Flaschen):0.0}, Material {X.Lager.Sum(a => a.MaterialKg + a.Depot.MaterialKg):0.0} kg, davon Depot E {X.Lager.Sum(a => a.Depot.Rationen):0.0} F {X.Lager.Sum(a => a.Depot.Flaschen):0.0}");
            Zeig("vorher ");
            var w = X.GetType().GetMethod("Waehle", I)!; var typ = Nullable.GetUnderlyingType(w.GetParameters()[1].ParameterType) ?? w.GetParameters()[1].ParameterType;
            var ctor = typ.GetConstructors().OrderByDescending(c => c.GetParameters().Length).First();
            var arg = ctor.GetParameters().Select(p => p.ParameterType.IsEnum ? Enum.Parse(p.ParameterType, "WenigerLager") : p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType) : null).ToArray();
            w.Invoke(X, new object[] { 1, ctor.Invoke(arg) });
            Zeig("nachher");
        });
    }

    public static void Sturmseil(int laeufe)
    {
        var I = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
        int sturmtage = 0, befehle = 0, zuFrueh = 0;
        for (int nr = 0; nr < laeufe; nr++)
        {
            var gesehen = new HashSet<DateOnly>(); DateOnly? sturm = null; var beispiel = false;
            try
            {
                Laeufe.Expedition(nr, (k, wo) =>
                {
                    var X = k.Expedition; if (X is null || !wo.StartsWith("expedition") || !gesehen.Add(X.Heute)) return;
                    var plan = X.Vorschlag().ToList();
                    if (sturm is { } s && X.Heute.DayNumber - s.DayNumber <= 2)
                        foreach (var a in plan.Where(a => a.Was.ToString() == "SeilePruefen")) { befehle++; if (X.Lager[a.Nach].SeileSeit < 7) zuFrueh++; }
                    if (X.Lager.Count > 2 && X.Lager[1].Steht && X.Berg.Wetter(X.Heute).ToString() == "Sturm") { sturmtage++; sturm = X.Heute; if (!beispiel && sturmtage <= 3) { beispiel = true; Console.WriteLine($"Lauf {nr}: Sturm am {X.Heute}, Tage seit letztem Prüfen {string.Join(",", X.Lager.Skip(1).Select(l => l.SeileSeit))}"); } }
                });
            }
            catch (Exception e) { Console.WriteLine($"Lauf {nr}: {e.GetType().Name}"); }
        }
        Console.WriteLine($"{laeufe} Expeditionen: {sturmtage} Sturmtage mit Seilen am Berg, in den 2 Tagen danach {befehle} Aufträge zum Seileprüfen, davon {zuFrueh} vor Ablauf der Woche (also wegen des Sturms)");
    }

    /// <summary>"Erst helfen, dann zittern": wartet je ein Schreck, und wie oft kommt er sofort, obwohl einer aus der Gruppe schwer verletzt daliegt?</summary>
    public static void Schreck(int laeufe)
    {
        int schritte = 0, neu = 0, sofort = 0, wartet = 0; string beispiel = null;
        var vorher = new Dictionary<MountainMaster.Kern.Entscheiden.Gemuet, (DateTime?, DateTime?)>();
        void Sieh(string lauf, string wo, IReadOnlyList<(int Nr, MountainMaster.Kern.Koerper K, MountainMaster.Kern.Entscheiden.Gemuet G)> leute)
        {
            foreach (var (nr, k, g) in leute)
            {
                if (g.Wartend != MountainMaster.Kern.Entscheiden.Reaktion.Nichts) wartet++;
                var jetzt = (g.SchockBis, g.SteigtNichtBis); bool alt = vorher.TryGetValue(g, out var v); vorher[g] = jetzt;
                if (!alt || jetzt == v || k.Tot || (jetzt.Item2 is null && jetzt.Item1 is null)) continue; neu++;
                var hilfe = leute.FirstOrDefault(o => o.Nr != nr && !o.K.Tot && MountainMaster.Kern.Koerperregeln.Schlimmste(o.K) >= MountainMaster.Kern.Stufe.Schwer);
                if (hilfe.K is not null) { sofort++; beispiel ??= $"{lauf} bei '{wo}': Nr {nr} hat den Schreck sofort, Nr {hilfe.Nr} liegt schwer verletzt in derselben Gruppe"; }
            }
        }
        for (int nr = 0; nr < laeufe; nr++)
        {
            try
            {
                Laeufe.Knoepfe(nr, nr % 4 == 3 ? null : nr % 4, (k, wo) =>
                {
                    schritte++;
                    if (k.Bergtour is { } t) foreach (var g in t.Gruppen) Sieh($"Spiel {nr}", wo, g.Leute.Select(l => (l.Nummer, l.Koerper, l.Gemuet)).ToList());
                    if (k.Abenteuer is { } a) foreach (var g in a.Gruppen) Sieh($"Spiel {nr}", wo, g.Leute.Select(l => (l.Nummer, l.Koerper, l.Gemuet)).ToList());
                });
            }
            catch (Exception) { }
            foreach (var ziel in new[] { "dschungel", "wueste", "eis" })
                try { Laeufe.Abenteuer(nr, ziel, (k, wo) => { schritte++; if (k.Abenteuer is { } a) foreach (var g in a.Gruppen) Sieh($"Abenteuer {nr} {ziel}", wo, g.Leute.Select(l => (l.Nummer, l.Koerper, l.Gemuet)).ToList()); }); }
                catch (Exception) { }
        }
        Console.WriteLine($"{laeufe} Spiele und {laeufe * 3} Abenteuer, {schritte} Schritte: {neu} mal neu erschrocken, davon {sofort} mal sofort, während einer aus der Gruppe schwer verletzt dalag. Ein Schreck hat je gewartet: {wartet} mal.");
        if (beispiel is not null) Console.WriteLine(beispiel);
    }

    /// <summary>Gezielt: in einer laufenden Tour stürzt einer schwer. Bekommt der Kamerad den Schreck sofort, obwohl der Verletzte Hilfe braucht?</summary>
    public static void Schreck2(int spiele)
    {
        var I = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
        int versuche = 0, sofort = 0, wartend = 0, schwer = 0; var zeilen = new List<string>();
        for (int nr = 0; nr < spiele && versuche < 40; nr++)
        {
            bool fertig = false;
            try
            {
                Laeufe.Knoepfe(nr, nr % 4 == 3 ? null : nr % 4, (k, wo) =>
                {
                    if (fertig || k.Bergtour is not { } t) return;
                    var g = t.Gruppen.FirstOrDefault(x => x.Leute.Count(l => !l.Koerper.Tot) >= 2); if (g is null) return; fertig = true;
                    var m = g.Leute.First(l => !l.Koerper.Tot); var andere = g.Leute.Where(l => l != m && !l.Koerper.Tot).ToList();
                    k.Koerperregeln.Verunglueckt(m.Koerper, new MountainMaster.Kern.Bewegung.Unfall(MountainMaster.Kern.Bewegung.Unfallursache.Sturz, MountainMaster.Kern.Bewegung.Unfallfolge.Schwer, 30, true), new MountainMaster.Kern.Zufall(nr));
                    if (m.Koerper.Tot || MountainMaster.Kern.Koerperregeln.Schlimmste(m.Koerper) < MountainMaster.Kern.Stufe.Schwer) return; schwer++;
                    var vor = andere.Select(l => (l.Gemuet.SchockBis, l.Gemuet.SteigtNichtBis)).ToList();
                    t.GetType().GetMethod("Pruefe", I)!.Invoke(t, new object?[] { g, m, 0, null, null });
                    for (int i = 0; i < andere.Count; i++)
                    {
                        var o = andere[i].Gemuet; versuche++;
                        if (o.Wartend != MountainMaster.Kern.Entscheiden.Reaktion.Nichts) wartend++;
                        else if ((o.SchockBis, o.SteigtNichtBis) != vor[i]) { sofort++; if (zeilen.Count < 3) zeilen.Add($"Spiel {nr}: Nr {m.Nummer} schwer verletzt, Kamerad Nr {andere[i].Nummer} sofort: Schock bis {o.SchockBis:dd.MM. HH:mm}, steigt nicht bis {o.SteigtNichtBis:dd.MM. HH:mm}"); }
                    }
                });
            }
            catch (Exception e) { if (zeilen.Count < 3) { var x = e; while (x.InnerException != null) x = x.InnerException; zeilen.Add($"Spiel {nr}: {x.GetType().Name} {string.Join(" / ", (x.StackTrace ?? "").Split((char)10).Take(6))}"); } }
        }
        foreach (var z in zeilen) Console.WriteLine(z);
        Console.WriteLine($"{schwer} schwere Stürze in laufenden Touren, {versuche} Kameraden: {sofort} mit Schreck oder Schock sofort, {wartend} wartend, Rest ohne Schreck");
    }

    /// <summary>Vermisstensuche: wie oft käme die Spielrechnung zu einem anderen Ergebnis, wenn man ihr Verletzung oder Ödem mitgäbe (was kein Aufruf tut)?</summary>
    public static void Aussicht()
    {
        var k = Laeufe.Neu(1); var l = k.GetType().GetProperty("Leiterregeln")?.GetValue(k);
        var krise = ((MountainMaster.Kern.Leiten.Leiterregeln)(l ?? k.GetType().GetProperty("Leiterregeln", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(k)!)).Krise;
        int alle = 0, schwer = 0, oedem = 0, suchtUmsonst = 0;
        foreach (var hoehe in new[] { 5500.0, 6500, 7500, 8300 })
            foreach (var schutz in new[] { MountainMaster.Kern.Leiten.Schutz.Zelt, MountainMaster.Kern.Leiten.Schutz.Biwak })
                for (int tage = 0; tage <= 8; tage++)
                {
                    alle++;
                    var ohne = krise.Aussicht(hoehe, schutz, tage, .5); var mit = krise.Aussicht(hoehe, schutz, tage, .5, verletzt: 4); var mitO = krise.Aussicht(hoehe, schutz, tage, .5, oedem: true);
                    if (ohne != mit) schwer++; if (ohne != mitO) oedem++;
                    if (ohne.ToString() != "Keine" && (mit.ToString() == "Keine" || mitO.ToString() == "Keine")) suchtUmsonst++;
                }
        Console.WriteLine($"{alle} Lagen (4 Höhen, Zelt und Biwak, 0 bis 8 Tage vermisst): anderes Ergebnis mit sehr schwerer Verletzung {schwer}, mit Ödem {oedem}; Aussicht angesetzt, obwohl es mit der Angabe keine gäbe: {suchtUmsonst}");
    }
}
