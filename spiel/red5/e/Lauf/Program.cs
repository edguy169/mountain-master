using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Notfall;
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
    case "verlaeufe":   // Art 13: je Messberg die schnellsten, langsamsten und toedlichsten Touren mit Nummer (fuer bergspur --nr)
    {
        var haupt = (Spielkern)typeof(MountainMaster.Tests.Eichen.Bergmessung).GetMethod("Haupt", (System.Reflection.BindingFlags)(-1))!.Invoke(null, null)!;
        foreach (string berg in Opt("berg").Split(','))
        {
            var b = MountainMaster.Tests.Eichen.Messberge.Alle(berg).First();
            var l = MountainMaster.Tests.Eichen.Bergmessung.Miss(haupt, b, Zahl("zahl", 200)).Select((t, i) => (t, i)).Where(x => x.t.Los).ToArray();
            string Z((MountainMaster.Tests.Eichen.Bergmessung.Tour t, int i) x) => $"Nr {x.i}: hinauf {x.t.Auf:0.0} h, ganz {x.t.Ganz:0.0} h, oben {(x.t.Oben ? "ja" : "nein")}, tot {x.t.Tote.Count}, K {string.Join("/", x.t.Koennen)}" + (x.t.Oben ? "" : $", {x.t.Ursache}");
            Console.WriteLine($"== {berg}: {l.Length} Touren");
            var ob = l.Where(x => x.t.Oben && x.t.Auf > 0).ToArray(); Console.WriteLine($" oben {ob.Length}: hinauf unter 12 h {ob.Count(x => x.t.Auf < 12)}, 12 bis 24 h {ob.Count(x => x.t.Auf >= 12 && x.t.Auf < 24)}, ueber 24 h {ob.Count(x => x.t.Auf >= 24)}; alle Touren ueber 48 h: {l.Count(x => x.t.Ganz > 48)}");
            var fest = l.Where(x => !x.t.Oben && x.t.Ganz >= 48).ToArray(); Console.WriteLine($" ueber 48 h ohne Gipfel: {fest.Length}; " + string.Join(", ", fest.GroupBy(x => x.t.Ursache + "/" + x.t.Genau).OrderByDescending(g => g.Count()).Take(5).Select(g => $"{g.Key}: {g.Count()} (z. B. Nr {g.First().i})")));
            Console.WriteLine(" schnellste oben: " + string.Join(" | ", l.Where(x => x.t.Oben).OrderBy(x => x.t.Auf > 0 ? x.t.Auf : x.t.Ganz).Take(5).Select(Z)));
            Console.WriteLine(" langsamste: " + string.Join(" | ", l.OrderByDescending(x => x.t.Ganz).Take(5).Select(Z)));
            Console.WriteLine(" kuerzeste: " + string.Join(" | ", l.OrderBy(x => x.t.Ganz).Take(5).Select(Z)));
            Console.WriteLine(" toedlichste: " + string.Join(" | ", l.OrderByDescending(x => x.t.Tote.Count).Take(5).Where(x => x.t.Tote.Count > 0).Select(x => Z(x) + " " + string.Join(",", x.t.Tote.Select(q => q.Woran)))));
        }
        break;
    }
    case "koennen":   // Stufe 6, 8, 10 am selben Berg: woran und wo sie sterben
    {
        var haupt = (Spielkern)typeof(MountainMaster.Tests.Eichen.Bergmessung).GetMethod("Haupt", (System.Reflection.BindingFlags)(-1))!.Invoke(null, null)!;
        var b0 = MountainMaster.Tests.Eichen.Messberge.Alle(Opt("berg", "denali")).First();
        foreach (int st in Opt("stufen", "6,10").Split(',').Select(int.Parse))
        {
            var b = b0 with { Art = "gewoehnlich", Teams = new[] { new MountainMaster.Tests.Eichen.Mischteam(1, st, st) } };
            var l = MountainMaster.Tests.Eichen.Bergmessung.Miss(haupt, b, Zahl("zahl", 1600)); var los = l.Where(t => t.Los).ToArray(); var tote = los.SelectMany(t => t.Tote).ToArray(); int leute = los.Sum(t => t.Leute + t.Traeger);
            Console.WriteLine($"{b.Name} Stufe {st}: Leute {leute}, Tote {tote.Length} ({100.0 * tote.Length / leute:0.00} je 100), Absturz {tote.Count(t => t.Woran == "Absturz")}, hinunter {tote.Count(t => t.Hinunter)}, Teamgroesse {los.Average(t => t.Leute):0.0}, Tour Tage {los.Average(t => t.Ganz) / 24:0.0}");
            foreach (var g in tote.Where(t => t.Woran == "Absturz").GroupBy(t => t.Wo).OrderByDescending(g => g.Count()).Take(6)) Console.WriteLine($"     {g.Count()} x {g.Key}");
        }
        break;
    }
    case "ohne":   // Art 30: dieselben Leute am selben Tag mit und ohne ein Teil: --karte --route --jahr --teil seil,helm --leute 1 --stufe 7 --zahl 400 --wer Allrounder
    {
        int jahr = Zahl("jahr", 2000), zahl = Zahl("zahl", 400), n = Zahl("leute", 1), stufe = Zahl("stufe", 7); var wer = Enum.Parse<Schwerpunkt>(Opt("wer", "Allrounder"));
        foreach (string teil in ("nichts," + Opt("teil", "seil")).Split(','))
        {
            Spielkern k = null; int los = 0, oben = 0, tote = 0, leuteZahl = 0; var stunden = new List<double>(); var woran = new Dictionary<string, int>();
            for (int i = 0; i < zahl; i++)
            {
                if (i % 40 == 0) { k?.Dispose(); k = W.Neu(Opt("karte"), jahr, 100 + i / 40); }
                var r = k.Gelaende!.Route(Opt("route"))!; var w = new Zufall($"red5e|ohne|{i}"); var leute = W.Leute(k, wer, stufe, n, jahr, w, i + 1);
                if (teil.StartsWith("urteil")) foreach (var x in leute) x[Faehigkeit.Risiko] = int.Parse(teil[6..]); var tag = W.Schoen(k, r, new DateOnly(jahr, 6 + i % 4, 1 + i % 27)); var tour = W.Beginne(k, leute, r, tag, w, kennt: teil == "kennt");
                if (teil == "muede") foreach (var m in tour.Gruppen[0].Leute) m.Koerper.GetType().GetProperty("Energie").SetValue(m.Koerper, 45.0);
                else if (teil == "wenigessen") foreach (var m in tour.Gruppen[0].Leute) m.Rationen = 1;
                else if (teil != "nichts" && teil != "kennt" && !teil.StartsWith("urteil")) foreach (var m in tour.Gruppen[0].Leute) m.Geher.Ausstattung[teil] = null;
                tour.Laufe(); los++; leuteZahl += n;
                var oG = tour.Gruppen.Where(g => g.WarOben).ToArray(); if (oG.Length > 0) { oben++; stunden.Add((oG.Min(g => g.ObenUm)!.Value - tour.Gruppen[0].Beginn).TotalHours); }
                foreach (var m in tour.Gruppen.SelectMany(g => g.Leute).Distinct()) if (!m.Lebt) { tote++; string u = m.Koerper.Ursache.ToString(); woran[u] = woran.GetValueOrDefault(u) + 1; }
            }
            stunden.Sort();
            Console.WriteLine($"{Opt("route")} {n} Leute K{stufe} ohne {teil,-16} oben {100.0 * oben / los:0}%, Tote {100.0 * tote / leuteZahl:0.00} je 100 ({tote}; {string.Join(" ", woran.OrderByDescending(x => x.Value).Take(4).Select(x => x.Key + " " + x.Value))}), Stunden bis oben (Mitte) {(stunden.Count == 0 ? 0 : stunden[stunden.Count / 2]):0.0}");
        }
        break;
    }
    case "gefahr":   // wie gefaehrlich eine Linie fuer gute Leute ist, je Probemonat; stdin: "karte route"
    {
        string z; while ((z = Console.ReadLine()) != null)
        {
            var t = z.Split(' '); using var k = W.Neu(t[0], Zahl("jahr", 1995), 1); var r = k.Gelaende!.Route(t[1])!; var teile = new List<string>();
            foreach (int monat in new[] { 4, 5, 7, 10 })
            {
                var regeln = new MountainMaster.Kern.Wert.Wertregeln(k.Daten!); var alt = regeln.Gefahrprobe;
                typeof(MountainMaster.Kern.Wert.Wertregeln).GetField("Gefahrprobe")!.SetValue(regeln, (alt.Koennen, monat, alt.MonatSued, alt.Uhr, alt.StundenAmTag));
                double p = new MountainMaster.Kern.Wert.Tourgefahr(k.Unterwegs, regeln, k.Koerperregeln).JeBegehung(r.Felder);
                teile.Add($"Monat {monat}: {100 * p:0.0}% Stufen {regeln.GefahrStufen(p)}");
            }
            Console.WriteLine($"{r.Id}: " + string.Join(" | ", teile));
        }
        break;
    }
    case "richt":   // eine Sache aendern: --berg --zahl [--jahr] [--koennen 7] [--setze pfad=wert] und Umgebung KARTE; --name fuer die Zeile
    {
        MountainMaster.Tests.Eichen.Bergmessung.Setze = Opt("setze", "");
        var haupt = (Spielkern)typeof(MountainMaster.Tests.Eichen.Bergmessung).GetMethod("Haupt", (System.Reflection.BindingFlags)(-1))!.Invoke(null, null)!;
        foreach (string berg in Opt("berg").Split(','))
        {
            var b = MountainMaster.Tests.Eichen.Messberge.Alle(berg).First(); if (Opt("jahr") is { } j) b = b with { Jahr = int.Parse(j) };
            var l = MountainMaster.Tests.Eichen.Bergmessung.Miss(haupt, b, Zahl("zahl", 400)); var los = l.Where(t => t.Los).ToArray(); var tote = los.SelectMany(t => t.Tote).ToArray(); int leute = Math.Max(1, los.Sum(t => t.Leute + t.Traeger));
            double Med(IEnumerable<double> x) { var a = x.Order().ToArray(); return a.Length == 0 ? 0 : a[a.Length / 2]; }
            Console.WriteLine($"{berg} {Opt("name", "normal"),-14} los {100.0 * los.Length / l.Length:0}% oben {100.0 * los.Sum(t => t.LeuteOben) / Math.Max(1, los.Sum(t => t.Leute)):0.0}% der Leute, Tote {100.0 * tote.Length / leute:0.00} je 100 ({tote.Length}; " + string.Join(" ", tote.GroupBy(t => t.Woran).OrderByDescending(g => g.Count()).Select(g => g.Key + " " + g.Count())) + $"), Stunden hinauf {Med(los.Where(t => t.Oben).Select(t => t.Auf)):0.0}");
        }
        break;
    }
    case "art":   // waghalsig, gewoehnlich, vorsichtig im Vergleich: woran, wann und wie lange
    {
        var haupt = (Spielkern)typeof(MountainMaster.Tests.Eichen.Bergmessung).GetMethod("Haupt", (System.Reflection.BindingFlags)(-1))!.Invoke(null, null)!;
        var b0 = MountainMaster.Tests.Eichen.Messberge.Alle(Opt("berg", "nordwand7")).First();
        foreach (string art in new[] { "waghalsig", "gewoehnlich", "vorsichtig" })
        {
            var b = b0 with { Art = art }; var l = MountainMaster.Tests.Eichen.Bergmessung.Miss(haupt, b, Zahl("zahl", 4000)); var los = l.Where(t => t.Los).ToArray(); var tote = los.SelectMany(t => t.Tote).ToArray(); int leute = los.Sum(t => t.Leute);
            double Med(IEnumerable<double> x) { var a = x.Order().ToArray(); return a.Length == 0 ? 0 : a[a.Length / 2]; }
            Console.WriteLine($"{b.Name} {art,-12} Teams {l.Length}, los {los.Length}, Leute oben {los.Sum(t => t.LeuteOben)} von {leute}, Tote {tote.Length} ({100.0 * tote.Length / leute:0.00} je 100), Steine {tote.Count(t => t.Woran == "Steinschlag")}, Absturz {tote.Count(t => t.Woran == "Absturz")}, hinunter {tote.Count(t => t.Hinunter)}, Stunden hinauf {Med(los.Where(t => t.Oben).Select(t => t.Auf)):0.0}, ganze Tour {Med(los.Select(t => t.Ganz)):0.0} (Mittel {los.Average(t => t.Ganz):0.0})");
        }
        break;
    }
    case "essen":   // was die Packliste dem Spieler an Essen gibt, gegen die wirkliche Dauer; stdin: "karte route jahr stufe"
    {
        string z; while ((z = Console.ReadLine()) != null)
        {
            var t = z.Split(' '); int jahr = int.Parse(t[2]), stufe = int.Parse(t[3]); using var k = W.Neu(t[0], jahr, 1); var r = k.Gelaende!.Route(t[1])!;
            var w = new Zufall("red5e|essen"); var leute = W.Leute(k, Schwerpunkt.Allrounder, stufe, 2, jahr, w, 1); var tag = W.Schoen(k, r, new DateOnly(jahr, 6, 5));
            var (auf, ab) = W.Ruf<ValueTuple<MountainMaster.Kern.Bewegung.Weg, MountainMaster.Kern.Bewegung.Weg>>(k, "Wege", r);
            var rech = k.Unterwegs.Rechnung;
            var p = k.Lagerplaner.Packliste.Baue(MountainMaster.Kern.Packliste.Felder(auf, rech, tag), MountainMaster.Kern.Packliste.Felder(ab, rech, tag), leute.Select(x => ((double)x[Faehigkeit.Fels], (double)x[Faehigkeit.Eis])).ToArray(), jahr);
            int ki = W.Ruf<int>(k, "Essenstage", leute, auf, ab);
            var tour = W.Beginne(k, leute, r, tag, w); foreach (var m in tour.Gruppen[0].Leute) m.Rationen = p.Naechte + 1;
            var beginn = tour.Gruppen[0].Beginn; tour.Laufe(); var gr = tour.Gruppen[0];
            Console.WriteLine($"{t[1]} {jahr} Stufe {stufe}: Packliste schaetzt {p.Stunden:0} h, {p.Naechte} Naechte, Essen {p.Naechte + 1} Tage | Teamrechnung Essen {ki} Tage | wirklich {(gr.Jetzt - beginn).TotalDays:0.0} Tage, oben {(gr.ObenUm is null ? "nein" : "ja")}, tot {tour.Gruppen.SelectMany(x => x.Leute).Count(m => m.Koerper.Tot)}, Ende {tour.Verlauf.Ende is not null}");
        }
        break;
    }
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
        var tag = W.Schoen(k, r, new DateOnly(jahr, Zahl("monat", 7), Zahl("tag", 5)));
        var t = W.Beginne(k, leute, r, tag, w, spieler: true); k.BeginneSzenen(); k.Texte.WaehleSprache(Opt("sprache", "de"));
        var g = k.Gelaende!; var gr = t.Gruppen[0];
        Console.WriteLine($"{r.Name} | Start {g.Z[gr.Auf.Stellen[0].FeldVon]:0} m, Ende der Route {g.Z[gr.Auf.Stellen[^1].FeldBis]:0} m | Abstieg {(gr.Ab.Route?.Id ?? "abseilen/anderer")} endet {g.Z[gr.Ab.Stellen[^1].FeldBis]:0} m");
        Console.WriteLine(Szenentouren.Lauf(k)); Wertung(k, t);
        if (args.Contains("--notfall")) foreach (var x in t.Ereignisse.Where(x => x.Kennung.StartsWith("notfall.") || x.Kennung.StartsWith("berg.gefunden") || x.Kennung.StartsWith("berg.suche") || x.Kennung is "berg.vermisst" or "berg.tot")) Console.WriteLine($"EREIGNIS {x.Kennung} {x.Tag:d.M.} {x.Uhr:0} Uhr, wer {string.Join(",", x.Beteiligte)}");
        if (args.Contains("--notfall")) { foreach (var x in (System.Collections.IEnumerable)t.GetType().GetProperty("Notmeldungen", (System.Reflection.BindingFlags)(-1))!.GetValue(t)!) Console.WriteLine("NOT " + x.ToString()!.Substring(0, Math.Min(200, x.ToString()!.Length))); foreach (var q in t.Gruppen) { var not = q.GetType().GetProperty("Not", (System.Reflection.BindingFlags)(-1))?.GetValue(q) ?? q.GetType().GetField("Not", (System.Reflection.BindingFlags)(-1))?.GetValue(q); Console.WriteLine($"GRUPPE {q.Stand}, Notlage {(not is Notlage n ? $"{n.Art} seit {n.Seit:d.M. HH:mm} gemeldet {n.Gemeldet:d.M. HH:mm}" : "keine")}"); } }
        if (Opt("punkt") != null) { var h = t.Verlauf.Stuecke.OrderByDescending(x => x.HoechsterPunkt).First(); Console.WriteLine($"PUNKT eingetragen {t.Verlauf.HoechsterPunkt():0} m (Felder {string.Join(",", h.Felder.Select(f => g.Z[f].ToString("0")))}, geschafft {h.Geschafft}, hinunter {h.Abwaerts}); Gruppen stehen auf {string.Join(" ", t.Gruppen.Select(q => $"{g.Z[q.Feld]:0}"))} m; hoechstes je begangenes Feld {t.Verlauf.Stuecke.SelectMany(x => x.Felder).Max(f => g.Z[f]):0} m");
            var folge = k.GetType().GetFields((System.Reflection.BindingFlags)(-1)).Select(f => f.GetValue(k)).OfType<MountainMaster.Kern.Szenen.Szenenfolge>().FirstOrDefault();
            if (folge != null) foreach (var sz in folge.Tagebuch.TakeLast(int.Parse(Opt("punkt")))) Console.WriteLine($"SZENE {sz.Nr} Feld {g.Z[sz.Feld]:0} m Ort {(sz.Ort < 0 ? g.Z[-1 - sz.Ort].ToString("0") : g.Orte[sz.Ort].Name + " " + g.Orte[sz.Ort].Z.ToString("0"))}"); }
        break;
    }
    case "gefunden":   // finden Retter jemanden lebend, was geschieht danach?
    {
        int jahr = Zahl("jahr", 2005); using var k = W.Neu(Opt("karte"), jahr, 1); var r = k.Gelaende!.Route(Opt("route"))!; int lief = 0, gef = 0, nichts = 0, tot = 0;
        for (int saat = Zahl("ab", 1); saat < Zahl("ab", 1) + Zahl("zahl", 100); saat++)
        {
            var w = new Zufall("red5e|" + saat);
            var leute = W.Leute(k, Enum.Parse<Schwerpunkt>(Opt("wer", "Allrounder")), Zahl("stufe", 6), Zahl("leute", 2), jahr, w, saat);
            var tag = W.Schoen(k, r, new DateOnly(jahr, Zahl("monat", 7), 1 + saat % 25));
            var t = W.Beginne(k, leute, r, tag, w, spieler: args.Contains("--spieler")); if (args.Contains("--spieler")) k.BeginneSzenen();
            var rp = t.GetType().GetProperty("Rettung", (System.Reflection.BindingFlags)(-1))!; if (rp.GetValue(t) is null) rp.SetValue(t, k.GetType().GetMethod("Notdienst", (System.Reflection.BindingFlags)(-1))!.Invoke(k, null));
            if (args.Contains("--spieler")) Szenentouren.Lauf(k); else t.Laufe(); lief++;
            if (args.Contains("--zeig")) Console.WriteLine($"Saat {saat}: Rettung {(rp.GetValue(t) is null ? "fehlt" : "da")}; " + string.Join(" ", t.Ereignisse.Where(x => x.Kennung.StartsWith("notfall.") || x.Kennung.StartsWith("berg.gefunden") || x.Kennung.StartsWith("berg.suche") || x.Kennung == "berg.vermisst").Select(x => $"{x.Kennung}@{x.Tag:d.M.}/{x.Uhr:0}")));
            var e = t.Ereignisse; int i = e.FindIndex(x => x.Kennung is "notfall.rettung_findet_lebend" or "berg.gefunden_lebend"); if (i < 0) continue; gef++;
            var danach = e.Skip(i + 1).Select(x => x.Kennung).Where(x => x.StartsWith("notfall.") || x.StartsWith("berg.helfer") || x.Contains("abgeholt") || x.Contains("rettung")).Distinct().ToList();
            bool hilfe = danach.Any(x => x.Contains("helfer") || x.Contains("abgeholt") || x.Contains("trupp") || x.Contains("flug") || x.Contains("hubschrauber"));
            int tote = t.Gruppen.SelectMany(x => x.Leute).Count(m => m.Koerper.Tot);
            if (!hilfe) { nichts++; if (tote > 0) tot++; if (nichts <= 6) Console.WriteLine($"Saat {saat}: gefunden {e[i].Tag:d.M.} {e[i].Uhr:0} Uhr, danach: {string.Join(" ", danach)}; tot {tote}, Ende {t.Verlauf.Ende}"); }
            else if (args.Contains("--hilfe") && gef - nichts <= 3) Console.WriteLine($"Saat {saat} MIT Hilfe: {string.Join(" ", danach)}; tot {tote}");
        }
        Console.WriteLine($"{Opt("route")}: {lief} Touren, lebend gefunden {gef}, danach keine Hilfe {nichts}, davon mit Toten {tot}");
        break;
    }
    case "finden":   // Spielertouren wie "tour": wie oft heisst es "Retter haben dich lebend gefunden", und was folgt?
    {
        int jahr = Zahl("jahr", 2005), lief = 0, gef = 0, gefTot = 0;
        for (int saat = Zahl("ab", 1); saat < Zahl("ab", 1) + Zahl("zahl", 40); saat++)
        {
            using var k = W.Neu(Opt("karte"), jahr, saat); var r = k.Gelaende!.Route(Opt("route"))!; var w = new Zufall("red5e|" + saat);
            var leute = W.Leute(k, Schwerpunkt.Allrounder, Zahl("stufe", 8), Zahl("leute", 2), jahr, w, saat);
            var tag = W.Schoen(k, r, new DateOnly(jahr, 7, 3)); var t = W.Beginne(k, leute, r, tag, w, spieler: true); k.BeginneSzenen(); k.Texte.WaehleSprache("de");
            string text = Szenentouren.Lauf(k); lief++; int i = text.IndexOf("Die Retter haben dich lebend gefunden"); if (i < 0) continue; gef++;
            string rest = text.Substring(i); bool tot = rest.Contains("Tote: Du ("); if (tot) gefTot++;
            var kopf = text.Substring(0, i); var zeile = kopf.Substring(kopf.LastIndexOf("\n[") + 1).Split('\n')[0];
            Console.WriteLine($"Saat {saat}: {zeile.Trim()}; danach tot {(tot ? "ja" : "nein")}: {string.Join(" / ", rest.Split('\n').Where(x => x.StartsWith("  Tote") || x.StartsWith("  Ausgang") || x.StartsWith("  Dauer")).Select(x => x.Trim()))}");
        }
        Console.WriteLine($"{Opt("route")} ab {Zahl("ab", 1)}: {lief} Touren, lebend gefunden {gef}, danach trotzdem gestorben {gefTot}");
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
    case "rueckwege":   // wie lange der Weg vom Fuss des Abstiegs zurueck zum Ausgangspunkt dauert, je waehlbarer Route
    {
        using var k0 = new Spielkern(Ort.Wurzel(), 1); k0.Starte(); int grenze = Zahl("stunden", 6), alle = 0, fehl = 0; var je = new List<(double, string)>();
        foreach (var geb in new MountainMaster.Kern.Seiten.Spiel.Reiseziele(Ort.Wurzel(), k0.Daten).Gebiete)
        {
            using var k = W.Neu(geb.Karte, Weltjahr.Letztes, 1);
            foreach (var b in geb.Berge)
                foreach (var r0 in MountainMaster.Kern.Seiten.Spiel.Reiseziele.Bekannte(b, Weltjahr.Letztes))
                {
                    try
                    {
                        var r = k.Gelaende!.Route(r0.Id); var w = new Zufall(1); var leute = W.Leute(k, Schwerpunkt.Allrounder, 7, 1, Weltjahr.Letztes, w, 0);
                        var t = W.Beginne(k, leute, r, W.Schoen(k, r, new DateOnly(Weltjahr.Letztes, 7, 1)), w); var g = t.Gruppen[0]; double h = W.Ruf<double>(t, "RueckwegStunden", g.Ab); alle++;
                        if (h >= grenze) je.Add((h, $"{h:0} h: {geb.Karte} {r0.Id}"));
                    }
                    catch (Exception e) { fehl++; if (fehl <= 3) Console.WriteLine($"geht nicht: {r0.Id}: {(e.InnerException ?? e).Message}"); }
                }
        }
        Console.WriteLine($"Routen geprueft: {alle}, nicht pruefbar: {fehl}, Rueckweg ab {grenze} h: {je.Count}");
        foreach (var (_, z) in je.OrderByDescending(x => x.Item1)) Console.WriteLine(z);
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
