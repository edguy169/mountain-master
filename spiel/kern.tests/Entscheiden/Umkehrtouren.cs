using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Entscheiden;

/// <summary>
/// Realistisch oder nicht (Auftrag S4.1): dieselben Touren wie in S3, jetzt mit Entscheiden und Umkehren, mit einem passenden und einem zu schwachen Team. Jede Tour hat ihre eigene Welt und ihre eigenen gewürfelten Leute.
/// </summary>
public static class Umkehrtouren
{
    public sealed record Fall(Probetouren.Tour Tour, Zielgewicht Ziel, int Passend, int Schwach, double Rationen);
    public static readonly Fall[] Alle =
    {
        new(Probetouren.Alle[3], Zielgewicht.Gross, 6, 4, 6), new(Probetouren.Alle[0], Zielgewicht.Gross, 6, 4, 6), new(Probetouren.Alle[1], Zielgewicht.Gross, 6, 4, 4), new(Probetouren.Alle[2], Zielgewicht.Normal, 4, 2, 2),
    };

    /// <summary>Fitz Roy und Cerro Torre, nur auf Verlangen (umkehr --nur Patagonien), Auftrag FIX-W. Hinunter seilen sie über den Aufstieg ab.</summary>
    public static readonly Fall[] Patagonien =
    {
        new(new("Patagonien, Fitz Roy Supercanaleta 1985", "massiv_10_fitz_roy_cerro_torre", "ROUTE_FITZ_ROY_SUPERCANALETA", "ROUTE_FITZ_ROY_SUPERCANALETA", 1985, Schwerpunkt.EisMixed, Vorlagenstufe.SehrGut, (1, 2), 3, 24, false), Zielgewicht.Gross, 7, 6, 5),
        new(new("Patagonien, Cerro Torre Compresor 1985", "massiv_10_fitz_roy_cerro_torre", "MM_NEU_CERRO_TORRE_VIA_DEL_COMPRESOR", "MM_NEU_CERRO_TORRE_VIA_DEL_COMPRESOR", 1985, Schwerpunkt.EisMixed, Vorlagenstufe.SehrGut, (1, 2), 3, 24, false), Zielgewicht.Gross, 7, 6, 5),
    };

    /// <summary>Erst suchen, wobei sich keiner weigert (P341), --ohne-erst rechnet die alte Regel.</summary>
    public static bool ErstAnders = true;
    /// <summary>Zum Vergleich so wie vor S4.4: Wer Hilfe braucht, für den endet die Tour.</summary>
    public static bool OhneRettung;

    public sealed class Ausgegangen { public bool Oben, Heil; public Gruppenstand Stand; public int Tote, Stuerze, Schwer, Biwaks; public double Stunden, Auf, UmkehrHoehe; public Dictionary<string, int> Woran = new(); public bool Geweigert; public string? Warum; public Bergtour Tour = null!; public Berggruppe Gruppe = null!; }

    private static readonly Lazy<Entscheidungsregeln> R = new(() => new Entscheidungsregeln(JahrTests.Daten["entscheiden_am_berg"]));
    public static readonly Lazy<Entscheidung> E = new(() => new Entscheidung(R.Value));
    public static readonly Lazy<Gemuetsregeln> G = new(() => new Gemuetsregeln(JahrTests.Daten["verfassung"]));
    public static readonly Lazy<Leiterregeln> L = new(() => new Leiterregeln(JahrTests.Daten["leiten"], JahrTests.Daten["wenn_es_schiefgeht"], E.Value));

    /// <summary>Zwei Leute nach der Vorlage, mit gewürfeltem Charakter wie im Spiel.</summary>
    public static Mitglied[] Leute(Fall f, WeltAmBerg welt, int stufe, Zufall w, int anzahl = 2)
    {
        var kern = KletterHilfe.Kern; var kartei = new Kartei(); var t = f.Tour; bool wand = t.Wand;
        var teile = BewegungHilfe.Alles.Where(x => x is not Teil.Suchgeraet && (wand || x is not (Teil.Nachzug or Teil.Trittleitern or Teil.Steigklemmen)) && (t.Gegend != Ort.Yosemite || x is not (Teil.Steigeisen or Teil.Pickel or Teil.Eisgeraete))).Append("biwaksack").Append("schlafsack").Concat(wand ? new[] { "schlafplatz" } : Array.Empty<string>()).ToArray();
        return Enumerable.Range(0, anzahl).Select(_ =>
        {
            Kletterer k; lock (kern) k = NeuerKletterer.AusVorlage(kern.Anlage, kartei, w, new Vorlage(t.Wer, (Vorlagenstufe)Math.Max(4, stufe)), t.Jahr, false, wieAndere: true).Fertig(kartei, w);
            if (stufe < 4) for (int i = 0; i < 10; i++) k.Koennen[i] = (byte)Math.Max(1, k.Koennen[i] - (4 - stufe));
            var ko = new Koerper(k, KoerperHilfe.Regeln); KoerperHilfe.Regeln.BeginneTour(ko, w);
            var g = new Geher(k, ko, Ausstattung.Neueste(welt.Jahr, teile)) { KenntWeg = true, LastKg = wand ? 11 : 7.5 }.NachCharakter(Blick.Von(k, kern.Eigenschaften).Zuege, BewegungHilfe.Regeln);
            var m = Mitglied.Von(g, kern.Eigenschaften, welt); m.Ziel = f.Ziel; m.Rationen = f.Rationen; return m;
        }).ToArray();
    }

    public static Ausgegangen Lauf(Fall f, int nr, int stufe, TextWriter? spur = null, Action<Beratung>? sieht = null, Action<Unterwegs>? vorher = null)
    {
        var t = f.Tour; var welt = BewegungHilfe.Welt(t.Gegend, t.Jahr, 7000 + nr); var w = new Zufall($"umkehr|{t.Name}|{nr}|{stufe}"); var u = Unterwegs.Baue(JahrTests.Daten, welt); vorher?.Invoke(u); var g = welt.Gelaende;
        var leute = Leute(f, welt, stufe, w); var r = BewegungHilfe.Regeln;
        var tag = new DateOnly(t.Jahr, t.Monate.Von, 1).AddDays((int)(w.Random() * (new DateOnly(t.Jahr, t.Monate.Bis, 28).DayNumber - new DateOnly(t.Jahr, t.Monate.Von, 1).DayNumber))); var ziel = g.Route(t.Auf)!;
        while (!Wetter.GuterTag(welt.Wetter.Tag(welt.Zone, g.Z[ziel.Felder[^1]], tag))) tag = tag.AddDays(1);
        Func<int, bool> steht = welt.Jahr.Steht;
        var v = new Vorausschau(u, KoerperHilfe.Regeln, new Lagerregeln(JahrTests.Daten["lager"]), R.Value); var tour = new Bergtour(v, E.Value, G.Value, L.Value, new Tourverlauf { Gegend = t.Gegend, Beginn = tag, BeginnUhr = t.Start, Ausgangspunkt = ziel.Felder[0] }, w) { Rettung = OhneRettung ? null : Notfall.NotfallHilfe.Dienst(g, t.Jahr), ErstEinenAnderenWeg = ErstAnders };
        var gr = new Berggruppe { Auf = Weg.Auf(g, ziel, r, false, steht), Ab = Weg.Auf(g, g.Route(t.Ab)!, r, true, steht), Beginn = tag.ToDateTime(TimeOnly.MinValue).AddHours(t.Start), Nachziehen = t.Wand }; gr.Leute.AddRange(leute);
        if (spur is not null) tour.Nachgesehen = b => { spur.WriteLine($"  {b.Gruppe.Jetzt:dd.MM. HH:mm} {g.Z[b.Gruppe.Feld],5:0} m Stelle {b.Gruppe.Stelle}/{b.Gruppe.Weg.Stellen.Count} {b.Lage}: " + string.Join(" | ", b.Leute.Select((p, i) => $"Grenze {b.Grenzen[i]:0} En {p.Energie:0} will {b.Moeglich[i][b.Beschluss.Wuensche[i].Nr].Art}, {b.Beschluss.Haltungen[i]}")) + " => " + b.Moeglich[0][b.Beschluss.Plan].Art); for (int i = 0; i < b.Leute.Count; i++) spur.WriteLine("       " + string.Join("  ", b.Moeglich[i].Select(m => $"{m.Art} G{E.Value.Gefahr(b.Leute[i], m, b.Leute):0}({m.Stunden:0.0}h c{m.Chance * 100:0.00}% s{m.Summe:0.0} f{m.Fehlversuche} {m.Wetter} r{m.Rueckweg:0.0}{(m.Nacht ? " N" : "")}{(m.VorratKnapp ? " V" : "")})"))); };
        string? warum = null; if (spur is null) tour.Nachgesehen = b => { if (warum is null && b.Moeglich[0][b.Beschluss.Plan].Art == Was.Umkehren) { var hart = Enumerable.Range(0, b.Leute.Count).SelectMany(i => b.Moeglich[i].Where(m => m.ZumZiel && m.Art is not (Was.Warten or Was.Biwak or Was.Pause)).Select(m => (m, G: E.Value.Gefahr(b.Leute[i], m) - b.Grenzen[i]))).OrderBy(x => x.G).Select(x => x.m).FirstOrDefault(); warum = hart is null ? $"{b.Lage}, nichts geht mehr weiter" : $"{b.Lage}: Wetter {hart.Wetter}" + (hart.Rueckweg < 1 ? ", Kraft reicht nicht" : hart.Rueckweg < 1.5 ? ", Kraft knapp" : "") + (hart.VorratKnapp ? ", Essen knapp" : "") + (hart.Chance > .02 ? ", Gefahr über 2 %" : hart.Chance > .005 ? ", Gefahr über 0,5 %" : "") + (hart.Summe < 0 ? ", zu schwer" : "") + (hart.Nacht ? ", Nacht" : ""); } };
        if (sieht is not null) tour.Nachgesehen += sieht; tour.Beginne(gr); int gemeldet = 0;
        if (spur is not null && nr < 0) { foreach (var x in gr.Auf.Stellen) spur.WriteLine($"{x.Nr} {g.Z[x.FeldVon]:0} m Wert {x.Wert} Ort {x.Ort} Steil {g.Steil[x.FeldVon]} Lager {g.Lager[x.FeldVon]} schläft {v.Nachtlager(leute, x.FeldVon, false, gr.Beginn).Was} erholt {v.KannSchlafen(leute, x.FeldVon, false, gr.Beginn.AddHours(18))} Nacht {string.Join("/", v.Bleiben(leute, x.FeldVon, gr.Beginn.AddHours(18), 9).Select(c => $"{c * 100:0.00} %"))} echt {u.Gefahren.Echt(x.FeldVon, tag, 23, new[] { 1 })} um 14 Uhr {u.Gefahren.Echt(x.FeldVon, tag, 14, new[] { 1 }).Stein:0.0000}"); }
        while (tour.Schritt()) if (spur is not null) for (; gemeldet < tour.Ereignisse.Count; gemeldet++) { var e = tour.Ereignisse[gemeldet]; spur.WriteLine($"{e.Tag:dd.MM.} {e.Uhr,5:0.0} {g.Z[e.Feld],5:0} m {e.Kennung,-26} {string.Join(",", e.Beteiligte)} {string.Join(" ", e.Werte)}  Energie {string.Join("/", leute.Select(l => $"{l.Koerper.Energie:0}"))} Verfassung {string.Join("/", leute.Select(l => $"{l.Koerper.Verfassung:0}"))}"); }
        if (spur is not null) for (; gemeldet < tour.Ereignisse.Count; gemeldet++) spur.WriteLine($"{tour.Ereignisse[gemeldet].Kennung}");
        var a = new Ausgegangen { Tour = tour, Gruppe = gr, Oben = tour.Gruppen.Any(x => x.WarOben), Geweigert = tour.WeilSichWerWeigert, Tote = leute.Count(l => !l.Lebt), Schwer = tour.Verlauf.Vorfaelle.Count(x => x.Art is Vorfallart.Schwer or Vorfallart.SehrSchwer), Stuerze = tour.Ereignisse.Count(x => x.Kennung is "berg.sturz" or "berg.absturz" or "berg.beinahe") };
        a.Stand = tour.Gruppen.Max(x => x.Stand); a.Heil = tour.Gruppen.All(x => x.Stand == Gruppenstand.Unten) && a.Tote == 0; a.Biwaks = tour.Ereignisse.Count(x => x.Kennung.StartsWith("berg.biwak")); a.Stunden = (tour.Gruppen.Max(x => x.Jetzt) - gr.Beginn).TotalHours;
        if (tour.Gruppen.Min(x => x.ObenUm) is { } ob) a.Auf = (ob - gr.Beginn).TotalHours;
        a.Warum = warum; var um = tour.Ereignisse.FirstOrDefault(x => x.Kennung == "berg.umkehr"); if (um is not null) a.UmkehrHoehe = g.Z[um.Feld];
        foreach (var l in leute) if (!l.Lebt) { string c = l.Koerper.Ursache.ToString(); a.Woran[c] = a.Woran.GetValueOrDefault(c) + 1; }
        return a;
    }

    /// <summary>Wie gefährlich jeder Stufe das schlimmste Stück vorkommt, für P334.</summary>
    public static void Stufen(TextWriter aus, string nur = "")
    {
        foreach (var f in Alle.Where(f => f.Tour.Name.Contains(nur)))
        {
            var t = f.Tour; var welt = BewegungHilfe.Welt(t.Gegend, t.Jahr, 1); var u = Unterwegs.Baue(JahrTests.Daten, welt); var p = new Routenpruefung(new Vorausschau(u, KoerperHilfe.Regeln, new Lagerregeln(JahrTests.Daten["lager"]), R.Value), E.Value); var r = BewegungHilfe.Regeln; var g = welt.Gelaende;
            for (int st = 2; st <= 8; st++)
            {
                var uhr = Stopwatch.StartNew(); var q = Leute(f, welt, st, new Zufall("s" + st)).Select(m => new Mitglied(m.Geher, Wesen.Keines) { Karte = m.Karte, Ziel = m.Ziel }).ToArray(); var auf = Weg.Auf(g, g.Route(t.Auf)!, r); var ab = Weg.Auf(g, g.Route(t.Ab)!, r, true); var wann = new DateTime(t.Jahr, 8, 1);
                var a = p.Schwerstes(q, auf, ab, wann, true); var b = p.Schwerstes(q, auf, ab, wann, true, true);
                aus.WriteLine($"{t.Name} Stufe {st}: alles {a.Gefahr:0} (Sturz {a.Sturz * 100:0.00} %, außen {a.Draussen * 100:0.00} %, Summe {a.Summe:0.0}, {a.Stunden:0.0} h), nur eigene Fehler {b.Gefahr:0} (Sturz {b.Sturz * 100:0.00} %, Summe {b.Summe:0.0}), {uhr.ElapsedMilliseconds} ms");
            }
        }
    }

    public static void Tabelle(int zahl, TextWriter aus, string nur = "", int? stufe = null)
    {
        foreach (var f in Alle.Concat(nur.Contains("Patagonien") ? Patagonien : Array.Empty<Fall>()).Where(f => f.Tour.Name.Contains(nur)))
            foreach (int st in stufe is int s ? new[] { s } : new[] { f.Passend, f.Schwach })
            {
                var uhr = Stopwatch.StartNew(); var l = new Ausgegangen[zahl]; Parallel.For(0, zahl, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, i => { var eine = Stopwatch.StartNew(); using var wecker = new Timer(_ => aus.WriteLine($"   LANGSAM: Tour {i} rechnet schon {eine.Elapsed.TotalSeconds:0} s"), null, 15000, 15000); l[i] = Lauf(f, i, st); l[i].Tour = null!; l[i].Gruppe = null!; }); double M(IEnumerable<double> x) { var y = x.OrderBy(z => z).ToArray(); return y.Length == 0 ? 0 : y[y.Length / 2]; }
                var oben = l.Where(e => e.Oben).ToArray(); var um = l.Where(e => !e.Oben).ToArray();
                aus.WriteLine($"{f.Tour.Name}, Stufe {st}: {zahl} Touren in {uhr.Elapsed.TotalSeconds:0} s");
                aus.WriteLine($"   oben {oben.Length}, gar nicht erst losgegangen {um.Count(e => e.Heil && e.Stunden < .01)}, umgekehrt und heil unten {um.Count(e => e.Heil && e.Stunden >= .01)} (davon {um.Count(e => e.Heil && e.Stunden >= .01 && e.Geweigert)}, weil einer sich weigerte), Tote {l.Sum(e => e.Tote)} in {l.Count(e => e.Tote > 0)} Touren, schwer verletzt {l.Sum(e => e.Schwer)}, Stürze je Tour {l.Average(e => e.Stuerze):0.00}, Biwaks {l.Average(e => e.Biwaks):0.0}");
                aus.WriteLine($"   hinauf {M(oben.Select(e => e.Auf)):0.0} h samt Biwaks (10 bis 90 %: {oben.Select(e => e.Auf).OrderBy(x => x).ElementAtOrDefault(oben.Length / 10):0} bis {oben.Select(e => e.Auf).OrderBy(x => x).ElementAtOrDefault(oben.Length * 9 / 10):0}), ganze Tour {M(oben.Where(e => e.Heil).Select(e => e.Stunden)):0.0} h, umgekehrt nach zusammen {M(um.Where(e => e.Heil && e.Stunden >= .01).Select(e => e.Stunden)):0.0} h, Umkehr auf {M(um.Where(e => e.Stunden >= .01).Select(e => e.UmkehrHoehe)):0} m");
                aus.WriteLine("   Warum umgekehrt: " + string.Join("; ", um.Where(e => e.Warum is not null).GroupBy(e => e.Warum).OrderByDescending(x => x.Count()).Take(8).Select(x => $"{x.Count()} {x.Key}")));
                aus.WriteLine("   Ende: " + string.Join(", ", l.GroupBy(e => e.Stand).OrderByDescending(x => x.Count()).Select(x => $"{x.Key} {x.Count()}")) + ". Woran: " + string.Join(", ", l.SelectMany(e => e.Woran).GroupBy(x => x.Key).OrderByDescending(x => x.Sum(y => y.Value)).Select(x => $"{x.Key} {x.Sum(y => y.Value)}")));
            }
    }
}
