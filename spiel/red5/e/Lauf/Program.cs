using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests;
using MountainMaster.Tests.Szenen;
using Red5E;

string Opt(string n, string d = null) { int i = Array.IndexOf(args, "--" + n); return i >= 0 && i + 1 < args.Length ? args[i + 1] : d; }
int Zahl(string n, int d) => int.Parse(Opt(n, d.ToString()));

void Wertung(Spielkern k, Bergtour t)
{
    int ich = t.Gruppen[0].Leute[0].Nummer; var v = t.Verlauf;
    Console.WriteLine($"Im Verlauf eingetragene Gipfel: {string.Join(", ", v.Gipfel.Select(x => k.Gelaende.Orte[x.Ort].Name))}");
    var pw = k.TourwertungFuer(n => k.Kartei[n].Frau).Rechne(v).Von(ich);
    if (pw is null) { Console.WriteLine("Wertung: nichts"); return; }
    Console.WriteLine($"Wertung: Ansehen {pw.Ansehen:0}, Ruhm {pw.Ruhm:0}, " + string.Join(" / ", pw.Leistungen.Select(l => $"Stufe {l.Stufe}: " + string.Join(", ", l.Gipfel.Select(g => $"{g.Berg.Name} {g.Berg.Hoehe:0} m [{string.Join(" ", g.Rekorde.Where(r => r.Zaehlt).Select(r => r.Art + ":" + r.Stufe))}]")))));
}

switch (args.Length > 0 ? args[0] : "")
{
    case "wert":   // was ein Gipfel fuers Ansehen zaehlt; stdin: "karte|Name"
    {
        string z; while ((z = Console.ReadLine()) != null)
        {
            var t = z.Split('|'); using var k = W.Neu(t[0], Zahl("jahr", 1990), 1); var g = k.Gelaende!;
            for (int i = 0; i < g.Orte.Count; i++)
            {
                var o = g.Orte[i]; if (o.Art != "gipfel" || o.Name != t[1]) continue;
                var a = k.Tourwertung.Buch.Gipfel(i);
                Console.WriteLine($"{t[0]}: {o.Name} {o.Z:0} m -> Bergwert {a.Ruhm:0}, Ansehen {a.Szene:0}, Eintrag '{a.Id}'");
            }
        }
        break;
    }
    case "tour":   // eine ganze Tour mit allen Texten und Bericht
    {
        int jahr = Zahl("jahr", 1990); long saat = Zahl("saat", 1);
        using var k = W.Neu(Opt("karte"), jahr, saat); var r = k.Gelaende!.Route(Opt("route"))!;
        var w = new Zufall("red5e|" + saat);
        var wer = Enum.Parse<Schwerpunkt>(Opt("wer", "Allrounder")); var leute = W.Leute(k, wer, Zahl("stufe", 6), Zahl("leute", 2), jahr, w, (int)saat);
        Console.WriteLine($"Route im Jahr {jahr} waehlbar: {(k.Welt.Jahr.Kennt(r.Nr) && MountainMaster.Kern.Seiten.Spiel.Reiseziele.Waehlbar(r) ? "ja" : "NEIN")} (Erstbegehung {r.Jahr})");
        var tag = W.Schoen(k, r, new DateOnly(jahr, Zahl("monat", 7), 5));
        var t = W.Beginne(k, leute, r, tag, w, spieler: true); k.BeginneSzenen(); k.Texte.WaehleSprache(Opt("sprache", "de"));
        var g = k.Gelaende!; var gr = t.Gruppen[0];
        Console.WriteLine($"{r.Name} | Start {g.Z[gr.Auf.Stellen[0].FeldVon]:0} m, Ende der Route {g.Z[gr.Auf.Stellen[^1].FeldBis]:0} m | Abstieg {(gr.Ab.Route?.Id ?? "abseilen/anderer")} endet {g.Z[gr.Ab.Stellen[^1].FeldBis]:0} m");
        Console.WriteLine(Szenentouren.Lauf(k)); Wertung(k, t);
        break;
    }
    case "kurz":   // viele Saaten, je eine Zeile; hilft, passende Touren zu finden
    {
        int jahr = Zahl("jahr", 1990); using var k = W.Neu(Opt("karte"), jahr, 1); var g = k.Gelaende!; var r = g.Route(Opt("route"))!; k.Texte.WaehleSprache("de");
        for (int saat = 1; saat <= Zahl("zahl", 20); saat++)
        {
            var w = new Zufall("red5e|" + saat);
            var leute = W.Leute(k, Enum.Parse<Schwerpunkt>(Opt("wer", "Allrounder")), Zahl("stufe", 6), Zahl("leute", 2), jahr, w, saat);
            var tag = W.Schoen(k, r, new DateOnly(jahr, Zahl("monat", 7), 1 + saat % 25));
            var t = W.Beginne(k, leute, r, tag, w); t.Laufe(); var v = t.Gruppen[0];
            if (v.ObenUm is not null && args.Contains("--wertung")) Wertung(k, t);
            Console.WriteLine($"Saat {saat}: oben {(v.ObenUm is { } o ? o.ToString("d.M. HH:mm") : "-")}, Ende {t.Verlauf.Ende}, tot {t.Gruppen.SelectMany(x => x.Leute).Count(m => m.Koerper.Tot)}");
        }
        break;
    }
    case "tief":   // waehlbare Routen, die weit unter dem Gipfel ihres Berges enden
    {
        using var k = new Spielkern(Ort.Wurzel(), 1); k.Starte(); int alle = 0, tief = 0, wort = 0; var je = new List<(double, string)>(); int grenze = Zahl("meter", 250);
        foreach (var geb in new MountainMaster.Kern.Seiten.Spiel.Reiseziele(Ort.Wurzel(), k.Daten).Gebiete)
            foreach (var b in geb.Berge)
                foreach (var r in MountainMaster.Kern.Seiten.Spiel.Reiseziele.Bekannte(b, Weltjahr.Letztes))
                {
                    if (r.Linie.Length < 2) continue; alle++; double ab = b.Hoehe - r.Linie.Max(p => p.Z); if (ab <= grenze) continue; tief++;
                    bool sagt = System.Text.RegularExpressions.Regex.IsMatch(r.Name, "(?i)pfeiler|pillar|sporn|schulter|shoulder|sattel|col|joch|band|ledge|traverse|überschreitung|vorgipfel|punkt|point|turm|tower|wand endet|bis |to "); if (sagt) wort++;
                    je.Add((ab, $"{geb.Karte}: {r.Id} endet {ab:0} m unter {b.Name} ({b.Hoehe:0} m){(sagt ? "" : " | Name sagt es nicht")}"));
                }
        Console.WriteLine($"waehlbare Routen mit Linie: {alle}, davon mehr als {grenze} m unter dem Gipfel: {tief}, Name deutet es an: {wort}");
        foreach (var (_, z) in je.OrderByDescending(x => x.Item1)) Console.WriteLine(z);
        break;
    }
    case "wand":   // Liste "karte route" auf stdin: Haelt das Spiel das Routenende fuer "in der Wand"?
    {
        var zeilen = new List<string>(); string z; while ((z = Console.ReadLine()) != null) if (z.Length > 0) zeilen.Add(z);
        var zahl = new Dictionary<string, int>();
        foreach (var gruppe in zeilen.Select(x => x.Split(' ')).GroupBy(x => x[0]))
        {
            using var k = W.Neu(gruppe.Key, Weltjahr.Letztes, 1);
            foreach (var x in gruppe)
            {
                var r = k.Gelaende.Route(x[1]); string e = MountainMaster.Kern.Linien.Wandende.Von(k.Gelaende, r.Felder[^1], k.Linienplaner.Regeln).ToString();
                zahl[e] = zahl.GetValueOrDefault(e) + 1; Console.WriteLine($"{e} {gruppe.Key} {x[1]}");
            }
        }
        Console.WriteLine(string.Join(", ", zahl.Select(x => $"{x.Key}: {x.Value}")));
        break;
    }
    case "klima":   // zone:hoehe ... --monat M : Mittel ueber 30 Jahre
    {
        using var k = new Spielkern(Ort.Wurzel(), 1); k.Starte(); var we = Wetter.Aus(k.Daten, 1); int m = Zahl("monat", 5);
        foreach (var a in args.Skip(1).Where(x => x.Contains(':')))
        {
            var p = a.Split(':'); double h = double.Parse(p[1]); var l = new List<Wetterschritt>(); int gut = 0, tage = 0;
            for (int j = 1970; j < 2000; j++) for (var d = new DateOnly(j, m, 1); d.Month == m; d = d.AddDays(1)) { var t = we.Tag(p[0], h, d); l.AddRange(t); tage++; if (Wetter.GuterTag(t)) gut++; }
            Console.WriteLine($"{p[0]} {h:0} m Monat {m}: {l.Average(x => x.Grad):0} Grad, Wind {l.Average(x => x.WindKmh):0} km/h, Sturm {100.0 * l.Count(x => x.Wind >= MountainMaster.Kern.Welt.Windstufe.Sturm) / l.Count:0} %, Schnee {l.Average(x => x.SchneeCm) * 3:0.0} cm/Tag, gute Tage {100.0 * gut / tage:0} %");
        }
        break;
    }
    case "steht":   // stehen diese Huetten im Jahr?
    {
        int jahr = Zahl("jahr", 1963); using var k = W.Neu(Opt("karte"), jahr, 1); var g = k.Gelaende!;
        foreach (var o in g.Orte.Where(o => o.Art == "huette" && o.Name.Contains(Opt("name", ""))))
            Console.WriteLine($"{jahr}: {o.Name}: steht {(k.Welt!.Jahr.Steht(o.Nr) ? "ja" : "nein")}, Baujahr {o.Baujahr?.ToString() ?? "unbekannt"}, in der Liste als unbekannt gefuehrt {(k.Welt.Jahr.UnterkunftOhneBaujahr.Contains(o.Nr) ? "ja" : "nein")}");
        break;
    }
    default: Console.WriteLine("Befehle: tour --karte K --route R [--saat N --jahr J --monat M --stufe S --leute N --wer Schwerpunkt]"); break;
}
