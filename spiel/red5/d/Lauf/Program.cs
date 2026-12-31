using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests;
using Red5E;

string Opt(string n, string d = null) { int i = Array.IndexOf(args, "--" + n); return i >= 0 && i + 1 < args.Length ? args[i + 1] : d; }
int Zahl(string n, int d) => int.Parse(Opt(n, d.ToString()));

switch (args.Length > 0 ? args[0] : "")
{
    case "routen":   // Routennamen einer Karte, die ein Wort enthalten
    {
        using var k = W.Neu(Opt("karte"), 1990, 1);
        foreach (var r in k.Gelaende!.Routen.Where(r => r.Name.Contains(Opt("wort", ""), StringComparison.OrdinalIgnoreCase) || r.Id.Contains(Opt("wort", ""), StringComparison.OrdinalIgnoreCase))) Console.WriteLine($"{r.Id} | {r.Name} | Fels {r.WertFels} Eis {r.WertEis} | leicht {r.LeichtesterWeg}");
        break;
    }
    case "solo":   // P1-2: allein mit Seil im Gepaeck, wie oft wird ohne Seil geklettert
    {
        int jahr = Zahl("jahr", 1990), zahl = Zahl("zahl", 40), ganzOhne = 0, mitSeil = 0, satz = 0, touren = 0; var summe = new Dictionary<string, int>();
        using var k = W.Neu(Opt("karte"), jahr, 100); var r = k.Gelaende!.Route(Opt("route"))!;
        for (int i = 0; i < zahl; i++)
        {
            var w = new Zufall($"red5d|solo|{i}"); var leute = W.Leute(k, Schwerpunkt.FelsBigWall, Zahl("stufe", 8), 1, jahr, w, i + 1);
            var tag = W.Schoen(k, r, new DateOnly(jahr, 6 + i % 4, 1 + i % 27)); var t = W.Beginne(k, leute, r, tag, w);
            var m = t.Gruppen[0].Leute[0]; if (m.Geher.Ausstattung.Hat(Teil.Seil)) mitSeil++;
            t.Laufe(); touren++;
            var kl = t.Verlauf.Stuecke.Where(s => s.Wert >= 3).ToArray(); foreach (var s in kl) summe[s.Seil.ToString()] = summe.GetValueOrDefault(s.Seil.ToString()) + 1;
            if (kl.Any(s => s.Seil == Seilart.OhneSeil)) ganzOhne++;
            if (t.Ereignisse.Any(e => e.Kennung == "berg.ohne_seil")) satz++;
        }
        Console.WriteLine($"{r.Name}: {touren} Alleingaenge, Seil im Gepaeck {mitSeil}, mit Stuecken ohne Seil (ab Wert 3) {ganzOhne}, Meldung 'ohne Seil' {satz} | Stuecke ab Wert 3 nach Seilart: {string.Join(", ", summe.Select(x => x.Key + "=" + x.Value))}");
        break;
    }
    case "solotext":   // P1-2: dieselben Alleingaenge als Spieler, wie oft steht der Satz vom Klettern ohne Seil im Text
    {
        int jahr = Zahl("jahr", 1990), zahl = Zahl("zahl", 10), mit = 0;
        for (int i = 0; i < zahl; i++)
        {
            using var k = W.Neu(Opt("karte"), jahr, 201 + i); var r = k.Gelaende!.Route(Opt("route"))!;
            var w = new Zufall($"red5d|solo|{i}"); var leute = W.Leute(k, Schwerpunkt.FelsBigWall, Zahl("stufe", 8), 1, jahr, w, i + 1);
            var tag = W.Schoen(k, r, new DateOnly(jahr, 6 + i % 4, 1 + i % 27)); var t = W.Beginne(k, leute, r, tag, w, spieler: true);
            k.BeginneSzenen(); k.Texte.WaehleSprache("en"); var text = MountainMaster.Tests.Szenen.Szenentouren.Lauf(k);
            var z = text.Split('\n').Where(x => x.Contains("No rope. Your hands") || x.Contains("nothing on you but your clothes") || x.Contains("very simple without a rope")).ToArray();
            if (z.Length > 0) { mit++; if (mit <= 2) Console.WriteLine("  Nr " + i + ": " + z[0].Trim()); }
        }
        Console.WriteLine($"{Opt("route")} {jahr}: Satz vom Klettern ohne Seil in {mit} von {zahl} Alleingaengen mit Seil im Gepaeck");
        break;
    }
    case "wand":   // P1-3: Routen mit leichtem Weg zum selben Ziel, bei denen es trotzdem die eigene schwere Route hinunter geht
    {
        using var k = W.Neu(Opt("karte"), 1990, 1); var g = k.Gelaende!; var m = typeof(Spielkern).GetMethod("Abstieg", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        foreach (var r in g.Routen)
        {
            if (r.Felder.Length < 2 || r.LeichtesterWeg || Math.Max(r.WertFels, r.WertEis) < 4) continue;
            if (!g.RoutenAmZiel(r.Ziel).Any(n => g.Routen[n].LeichtesterWeg && g.Routen[n].Felder.Length > 1 && g.Routen[n].Id != r.Id)) continue;
            Weg w; try { w = (Weg)m.Invoke(k, new object[] { r }); } catch (Exception e) { Console.WriteLine($"FEHLER {r.Id} {e.InnerException?.Message}"); continue; }
            var fr = new HashSet<int>(r.Felder); bool eigen = w.Stellen.Count(x => fr.Contains(x.FeldBis)) >= 0.95 * w.Stellen.Count;
            Console.WriteLine($"{(eigen ? "WAND" : "weg")} {r.Id} Fels {r.WertFels} Eis {r.WertEis}");
        }
        break;
    }
    case "oben":   // P1-29: letzte Wegstuecke unter dem Gipfel
    {
        using var k = W.Neu(Opt("karte"), 1975, 1); var g = k.Gelaende!;
        foreach (var r in g.Routen.Where(r => r.Id.Contains(Opt("wort", ""))))
        {
            var t = string.Join(" ", r.Felder.TakeLast(8).Select(f => $"{f}:{Math.Round((double)g.Z[f])}/{g.Lager[f]}"));
            Console.WriteLine($"{r.Id}: letzte Felder Hoehe/Lagerplatz: {t}");
        }
        break;
    }
    case "spalte":   // wo noch zu P3-F1: welche Angaben die abgespaltene Gruppe verliert
    {
        using var k = W.Neu(Opt("karte"), 1990, 100); var r = k.Gelaende!.Route(Opt("route"))!;
        var w = new Zufall("red5d|spalte"); var leute = W.Leute(k, Schwerpunkt.Allrounder, 7, 4, 1990, w, 1);
        var t = W.Beginne(k, leute, r, W.Schoen(k, r, new DateOnly(1990, 7, 5)), w); var g = t.Gruppen[0];
        var typ = typeof(Berggruppe); var alle = (System.Reflection.BindingFlags)(-1);
        object Lies(Berggruppe x, string n) => typ.GetProperty(n, alle) is { } pr ? pr.GetValue(x) : typ.GetField(n, alle)!.GetValue(x);
        void Setze(string n, object v) { if (typ.GetProperty(n, alle) is { } pr && pr.SetMethod is not null) pr.SetValue(g, v); else if (typ.GetField(n, alle) is { } f) f.SetValue(g, v); else typ.GetField($"<{n}>k__BackingField", alle)!.SetValue(g, v); }
        Setze("Umkehrzeit", (DateTime?)g.Beginn.AddHours(8)); Setze("HalbeRationen", true); Setze("NurHinunter", true); Setze("NurHin", true); Setze("Gipfeltag", true); Setze("SchautOben", true);
        var neu = W.Ruf<Berggruppe>(t, "Teile", g, (IReadOnlyList<Mitglied>)g.Leute.Take(2).ToArray());
        foreach (var n in new[] { "Umkehrzeit", "HalbeRationen", "NurHinunter", "NurHin", "Gipfeltag", "SchautOben", "Stelle", "Verirrt" }) Console.WriteLine($"{n,-14} alte Gruppe {Lies(g, n) ?? "leer"} | neue Gruppe {Lies(neu, n) ?? "leer"}");
        break;
    }
    default: Console.WriteLine("?"); break;
}
