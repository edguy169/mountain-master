// Viele ganze Touren, Expeditionen und Abenteuer ohne Oberfläche. Schreibt jedes Ereignis, jede Körpermeldung und jeden gezeigten Satz mit seiner Lage mit.
// Aufruf: massen <tour|expedition|abenteuer> <von> <bis> <Ausgabe.tsv>
// Zeilen: E = Ereignis, K = Körpermeldung, S = Satz. Spalten siehe unten.
using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Szenen;
using MountainMaster.Tests.Szenen;
using MountainMaster.Tests.Leiten;
using MountainMaster.Tests.Abenteuer;
using System.Globalization;
using MountainMaster.Kern.Welt;

var ic = CultureInfo.InvariantCulture;
string was = args[0]; int von = int.Parse(args[1]), bis = int.Parse(args[2]);
using var w = new StreamWriter(args[3]);
string Sauber(string s) => s.Replace('\t', ' ').Replace('\n', ' ');
var gesehen = new HashSet<object>(ReferenceEqualityComparer.Instance);

if (was == "passt")
{
    // Fragt das Programm selbst, ob eine Fassung in einer bestimmten Lage gewählt werden darf. Eingabe (args[4]): schluessel TAB person TAB leute TAB zeit
    var t0 = Szenentouren.Alle[0];
    using var k = Szenentouren.Kern(t0, 1, default, 1, 4);
    foreach (var z in File.ReadAllLines(args[4]))
    {
        var p = z.Split('\t'); string kennung = p[0][..p[0].LastIndexOf('_')]; int n = int.Parse(p[2]);
        var lage = new Berglage(Person: p[1] == "-" ? null : p[1], Allein: n == 1, Zeit: p[3] == "-" ? null : p[3], Gelaende: p.Length > 4 ? p[4] : null) { Zahl = n };
        var texte = kennung.StartsWith("abenteuer.") ? k.Texte.Abenteuer : k.Texte.Berg;
        bool ja = texte.Passende(kennung, lage).Any(f => f.Schluessel == p[0]);
        w.WriteLine($"{p[0]}\t{p[1]}\tleute={n}\tzeit={p[3]}\t{(ja ? "passt" : "passt nicht")}\t{texte.Englisch(p[0])}");
    }
}
else if (was == "tour")
{
    for (int n = von; n < bis; n++)
    {
        var r = new Random(n);
        var t = Szenentouren.Alle[n % Szenentouren.Alle.Length] with { Monat = 1 + r.Next(12), Rationen = new[] { .5, 2.0, 4, 6 }[r.Next(4)] };
        int leute = 1 + r.Next(4), stufe = 2 + r.Next(7); var weise = r.Next(2) == 0 ? Spielweise.BeiGefahr : default;
        string lauf = $"{n}:{t.Name}:leute={leute}:stufe={stufe}:monat={t.Monat}";
        try
        {
            using var k = Szenentouren.Kern(t, n, weise, leute, stufe);
            var f = k.Szenen; int szenen = 0, bein = r.Next(4) == 0 ? 3 + r.Next(12) : -1; gesehen.Clear();
            void Schreib(Bergereignis e) { if (gesehen.Add(e)) w.WriteLine($"E\t{lauf}\t{szenen + 1}\t{e.Kennung}\t{(e.Bemerkt is null ? "alle" : string.Join(",", e.Bemerkt))}\t{e.Tag:yyyy-MM-dd}\t{e.Uhr.ToString("0.00", ic)}\t{string.Join(",", e.Beteiligte)}"); }
            Prueflog.E = Schreib; // hängt nur in der Kopie mit Mitschreibstelle
            Prueflog.N = x => w.WriteLine($"N\t{lauf}\t{szenen + 1}\t{x}"); // N = Satz gesucht, keiner gefunden
            void Ereignisse() { foreach (var e in k.Bergtour.Ereignisse) Schreib(e); }
            while (f.Weiter() is { } s && ++szenen < 600)
            {
                Ereignisse();
                var g = k.Bergtour.Gruppen[0];
                string lage = $"uhr={s.Uhr.ToString("0.0", ic)};tag={s.Tag:yyyy-MM-dd};gruppe={g.Leute.Count};leben={g.Lebende.Count()};gruppen={k.Bergtour.Gruppen.Count};notfall={s.Notfall}";
                foreach (var (teil, liste) in new[] { ("ergebnis", s.Ergebnis), ("jetzt", s.Jetzt), ("gesagt", s.Gesagt) })
                    foreach (var x in liste) w.WriteLine($"S\t{lauf}\t{szenen}\t{x.Kennung}\t{teil}\t{x.Schluessel}\t{lage}\t{Sauber(f.Text(x))}");
                // G_WAHL=1: welche Möglichkeiten dem Spieler gezeigt werden, mit Wetter, Dunkelheit, Energie und Verletzung in diesem Moment
                if (Environment.GetEnvironmentVariable("G_WAHL") == "1" && s.Wahlen.Any(q => q.Geht))
                    w.WriteLine($"W\t{lauf}\t{szenen}\t{lage};energie={g.Lebende.Min(l => l.Koerper.Energie).ToString("0", ic)};schwer={g.Lebende.Max(l => (int)MountainMaster.Kern.Koerperregeln.Schlimmste(l.Koerper))};frei={g.Frei}\t{string.Join(",", s.Wahlen.Where(q => q.Geht).Select(q => q.Art))}\t{string.Join(",", s.Jetzt.Concat(s.Ergebnis).Select(x => x.Kennung))}");
                if (s.Wahlen.Any(q => q.Geht))
                {
                    var geht = s.Wahlen.Select((q, i) => (q, i)).Where(x => x.q.Geht).Select(x => x.i).ToArray();
                    f.Waehle(r.Next(3) == 0 ? geht[r.Next(geht.Length)] : Szenentouren.Rat(s));
                }
                Ereignisse();
                if (szenen == bein) { var opfer = k.Bergtour.Gruppen[0].Leute[r.Next(k.Bergtour.Gruppen[0].Leute.Count)]; k.Koerperregeln.Verletze(opfer.Koerper, Zustandsart.Beinbruch, Stufe.Schwer); }
            }
            Ereignisse();
            // T = Satz im Tagebuch (auch aus übersprungenen Szenen)
            foreach (var s in f.Tagebuch) foreach (var x in s.Ergebnis.Concat(s.Jetzt).Concat(s.Gesagt)) w.WriteLine($"T\t{lauf}\t{s.Nr}\t{x.Kennung}\t{x.Schluessel}");
        }
        catch (Exception e) { w.WriteLine($"X\t{lauf}\t0\t{e.GetType().Name}: {Sauber(e.Message)}"); }
        w.Flush();
    }
}

if (was == "expedition")
{
    var kern = EverestKarte.Kern(); if (kern is null) throw new InvalidOperationException("Everest fehlt");
    for (int n = von; n < bis; n++)
    {
        var r = new Random(n); int kl = 2 + r.Next(9), tr = r.Next(3) == 0 ? 0 : 4 + r.Next(16), ko = 3 + r.Next(6), jahr = 1963 + r.Next(35), tage = 30 + r.Next(60); bool fl = r.Next(3) > 0;
        string lauf = $"{n}:everest:leute={kl}:traeger={tr}:koennen={ko}:jahr={jahr}:tage={tage}:flaschen={fl}";
        try
        {
            var (e, _, _) = EverestKarte.Beginne(kern, n, kl, tr, ko, jahr, tage, fl, spieler: true);
            // G_KG=1: wie schwer eine Sauerstoffflasche im Plan ist, je nach Jahr
            if (Environment.GetEnvironmentVariable("G_KG") == "1") { var b = e.Plan.Bedarf.Length > 0 ? e.Plan.Bedarf[^1] : null; if (b is not null && b.Flaschen > 0) w.WriteLine($"G\t{lauf}\tjahr={jahr}\tflaschen={b.Flaschen.ToString(ic)}\tkg_je_flasche={((b.Kg - b.MaterialKg - b.Rationen) / b.Flaschen).ToString("0.00", ic)}"); }
            var l = kern.BeginneLagerszenen(e.Leute.First(x => x.M.Spieler).Nummer); gesehen.Clear(); int szenen = 0, meld = 0, tagNr = 0;
            Prueflog.E = x => { if (gesehen.Add(x)) w.WriteLine($"E\t{lauf}\t{tagNr}\t{x.Kennung}\t{(x.Bemerkt is null ? "alle" : string.Join(",", x.Bemerkt))}\t{x.Tag:yyyy-MM-dd}\t{x.Uhr.ToString("0.00", ic)}\t{string.Join(",", x.Beteiligte)}"); };
            Prueflog.D = x => w.WriteLine($"D\t{lauf}\t{tagNr}\t{x.Kennung}"); // D = der Spieler hat es laut Programm selbst miterlebt
            Prueflog.N = x => w.WriteLine($"N\t{lauf}\t{tagNr}\t{x}");
            while (e.Stand == Expeditionsstand.Laeuft && tagNr < 150)
            {
                tagNr++;
                if (e.Sturmfrage is not null) e.AntworteSturm(r.Next(3) == 0);
                if (e.AlleinFrage) e.GehtAllein(r.Next(2) == 0);
                if (e.Stand != Expeditionsstand.Laeuft) break;
                e.Tag(e.Vorschlag());
                // G_ABSAGE=1: meldet das Spiel "Zeit reicht nicht", wird wie mit dem Knopf "Call it off" abgebrochen
                if (Environment.GetEnvironmentVariable("G_ABSAGE") == "1" && e.StehtAn().Contains(Haltegrund.ZeitReichtNicht)) { e.BrichAb(); w.WriteLine($"Z\t{lauf}\t{tagNr}\t{e.Stand}"); }
                for (; meld < e.Meldungen.Count; meld++) { var m = e.Meldungen[meld]; w.WriteLine($"K\t{lauf}\t{tagNr}\t{m.Was}\t{m.Kletterer}\t{m.Kletterer == l.Erzaehler.Spieler}"); }
                var s = l.Tag();
                if (s is null) continue;
                szenen++;
                var ich = e.Leute.First(x => x.M.Spieler);
                string lage = $"uhr={s.Uhr.ToString("0.0", ic)};tag={s.Tag:yyyy-MM-dd};leben={e.Leute.Count(x => x.M.Lebt)};wo={ich.Wo};notfall={s.Notfall}";
                foreach (var (teil, liste) in new[] { ("ergebnis", s.Ergebnis), ("jetzt", s.Jetzt), ("gesagt", s.Gesagt) })
                    foreach (var x in liste) w.WriteLine($"S\t{lauf}\t{tagNr}\t{x.Kennung}\t{teil}\t{x.Schluessel}\t{lage}\t{Sauber(l.Erzaehler.Text(x))}");
            }
            // G_KARTE=1: wie viele Lagerfelder bis zum hoechsten erreichten Platz kennt jeder, der dort war, als "bekannt" (Stufe 3)
            if (Environment.GetEnvironmentVariable("G_KARTE") == "1") foreach (var x in e.Leute) if (x.M.Karte is { } ka)
            { var felder = e.Lager.Select(y => y.Feld).ToArray(); w.WriteLine($"C\t{lauf}\t{x.M.Nummer}\twarOben={x.WarOben}\tlager={x.Wo}\tfelder={felder.Length}\tbekannt={felder.Count(f => (int)ka.Schwierigkeit(f) == 3)}"); }
            foreach (var x in e.Ereignisse) if (gesehen.Add(x)) w.WriteLine($"E\t{lauf}\t{tagNr}\t{x.Kennung}\tungelesen\t{x.Tag:yyyy-MM-dd}\t{x.Uhr.ToString("0.00", ic)}\t{string.Join(",", x.Beteiligte)}");
        }
        catch (Exception x) { w.WriteLine($"X\t{lauf}\t0\t{x.GetType().Name}: {Sauber(x.Message)}"); }
        w.Flush();
    }
}

if (was == "abenteuer")
{
    using var kern = new Spielkern(MountainMaster.Tests.Ort.Wurzel(), 7); kern.Starte();
    var alle = kern.Abenteuerregeln.Alle.ToArray();
    for (int n = von; n < bis; n++)
    {
        var r = new Random(n); var a = alle[n % alle.Length]; int leute = 1 + r.Next(5), ko = 3 + r.Next(6); int jahr = a.VergleichJahr;
        string lauf = $"{n}:{a.Kurz}:leute={leute}:koennen={ko}";
        try
        {
            kern.Kartei.Leeren(); kern.VergissKoerper();
            var team = Enumerable.Range(0, leute).Select(i => kern.AbenteuerMitglied(kern.Kartei.Nimm(new Kletterer { Vorname = "ABCDEFGH"[i].ToString(), Nachname = "Probe", Geburtstag = new DateOnly(jahr - 30, 1, 1), Koennen = Enumerable.Repeat((byte)ko, 10).ToArray() }).Nummer, i == 0)).ToArray();
            var t = kern.BeginneAbenteuer(a.Ziel, Abenteuerregeln.Los(a, jahr).AddDays(r.Next(300) - 100), team, saat: 1000 + n, schlitten: Environment.GetEnvironmentVariable("G_GETRAGEN") != "1");
            int ich = t.Gruppen[0].Leute[0].Nummer; var sagt = new Abenteuererzaehler(kern, t, ich); int tagNr = 0;
            while (!t.Fertig && tagNr < 400)
            {
                tagNr++;
                for (int q9 = 0; q9 < 20 && t.Frage is { } f; q9++) t.Antworte(r.Next(3) == 0 ? r.Next(f.Wahlen.Count) : 0);
                if (t.Fertig) break;
                t.Tag();
                var meine = t.Gruppen.FirstOrDefault(g => g.Leute.Any(q => q.Nummer == ich));
                foreach (var e in t.Ereignisse)
                {
                    bool mein = meine is not null && e.Gruppe == meine.Nr; var s = sagt.Waehle(e);
                    w.WriteLine($"E\t{lauf}\t{tagNr}\t{e.Kennung}\t{(mein ? "meine" : "andere")}\t{e.Tag:yyyy-MM-dd}\t{e.Uhr.ToString("0.00", ic)}\t{string.Join(",", e.Beteiligte)}\t{(s is null ? "ohne Satz" : "Satz")}");
                    if (s is not null && mein) w.WriteLine($"S\t{lauf}\t{tagNr}\t{e.Kennung}\t{(s.Gesprochen ? "gesagt" : "jetzt")}\t{s.Schluessel}\tuhr={s.Uhr.ToString("0.0", ic)};tag={s.Tag:yyyy-MM-dd};leben={meine.Lebende.Count()};gruppe={meine.Leute.Count};boden={t.Karte.AbschnittBei(meine.Km).Boden};zustand={e.Zustand}\t{Sauber(Abenteuererzaehler.Lies(kern, t.Karte, s))}");
                }
                t.Ereignisse.Clear();
            }
        }
        catch (Exception x) { w.WriteLine($"X\t{lauf}\t0\t{x.GetType().Name}: {Sauber(x.Message)} {Sauber(x.StackTrace ?? "").Substring(0, Math.Min(200, (x.StackTrace ?? "").Length))}"); }
        w.Flush();
    }
}

// massen absage 1 10 <aus>: spielergeführte Expedition bis "Zeit reicht nicht", dann abbrechen wie der Knopf "Call it off" (x.BrichAb())
if (was == "absage")
    for (int nr = von; nr <= bis; nr++)
    {
        var s = ExpeditionTests.Neu(nr, 4, 0, koennen: 8, spieler: 1);
        while (s.Stand == Expeditionsstand.Laeuft && s.TagNr < 60) { var (g, _) = s.Weiter(true); if (!g.Contains(Haltegrund.ZeitReichtNicht)) continue; s.BrichAb(); while (s.ZiehtAb) s.Tag(); w.WriteLine($"Z\t{nr}\t{s.TagNr}\t{s.Stand}"); break; }
    }
