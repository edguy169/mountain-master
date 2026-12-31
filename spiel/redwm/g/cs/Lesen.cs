using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Tests.Karriere;
using MountainMaster.Tests.Karriere.Ereignisse;

namespace MountainMaster.Tests.RedWM;

/// <summary>Spielt eine Karriere, macht jeden gezeigten Satz auf Deutsch und Englisch fertig und schreibt auf, was sich beim Spieler ändert und was dazu gesagt wird.</summary>
public static partial class Red
{
    sealed class Gezeigt { public string weg { get; set; } = ""; public int zahl { get; set; } public List<string> de { get; set; } = new(); public List<string> en { get; set; } = new(); public List<string> schlecht { get; set; } = new(); public List<string> handy { get; set; } = new(); }
    sealed class Aenderung { public int zahl { get; set; } public int ohne { get; set; } public SortedDictionary<string, int> mit { get; set; } = new(StringComparer.Ordinal); public List<string> beispiele { get; set; } = new(); }

    static void Lesen(int saat, int jahre, int leute, string nach)
    {
        var alle = new SortedDictionary<string, Gezeigt>(StringComparer.Ordinal);
        var aend = new SortedDictionary<string, Aenderung>(StringComparer.Ordinal);
        var heute = new List<string>();
        var z = new Random(saat);
        var k = Ereignisprobe.Anfang(saat, leute);
        Texte Neu(string sprache) { var b = new LadeBericht(); var t = Texte.Lade(Path.Combine(Directory.GetCurrentDirectory(), "spiel", "texte"), b); typeof(Texte).GetProperty("Sprache")!.SetValue(t, sprache); return t; }
        var de = Neu("de"); var en = Neu("en");
        void Nimm(string weg, TextRef r)
        {
            string s = r.Schluessel;
            if (!alle.TryGetValue(s, out var g)) alle[s] = g = new Gezeigt { weg = weg };
            g.zahl++; heute.Add(s);
            string Mach(Texte t) { try { return Ruhmtexte.Satz(t, r); } catch (Exception e) { return "FEHLER " + e.Message; } }
            string d = Mach(de), e = Mach(en), roh = de.Hole(r);
            if (Environment.GetEnvironmentVariable("RED_MIT") is { Length: > 0 } mit && mit.Split(',').Any(s.Contains)) Console.WriteLine($"MIT {k.Heute:dd.MM.yyyy} Figur {k.Spieler} {s} | {d}");
            foreach (var (l, x) in new[] { (g.de, d), (g.en, e) }) if (l.Count < 5 && !l.Contains(x)) l.Add(x);
            foreach (string x in new[] { d, e })
                if ((x.Contains('{') || x.Contains('[') || x.Contains('@') || x.Contains("  ") || x.Contains(" .") || x.Contains("..") || x.Contains(" ,") || x.Contains("FEHLER") || x.Contains("OBJ_") || x.Contains("ROUTE_") || System.Text.RegularExpressions.Regex.IsMatch(x, @"(^| )-\d")) && g.schlecht.Count < 4 && !g.schlecht.Contains(x)) g.schlecht.Add(x);
            // die Startseite macht Fragen, Antworten und Halte nur mit Hole fertig, ohne die verschachtelten Texte
            if ((weg is "halt" or "frage" || weg.StartsWith("antwort")) && roh.TrimEnd() != d && g.handy.Count < 3) g.handy.Add(roh);
        }
        RedMarke.Zeig = Nimm;
        void Horche(Karrierewelt w)
        {
            w.Verteiler.Hoere<PostDa>("red", m => { if (w.Ruhm.Post.FirstOrDefault(p => p.Nr == m.Nr) is { } p) Nimm("post", p.Text); });
            w.Verteiler.Hoere<ZeitungDa>("red", m => { foreach (var x in w.Ruhm.Zeitung.Last(q => q.Jahr == m.Jahr && q.Monat == m.Monat).Meldungen) Nimm("zeitung", x.Text); });
        }
        Horche(k);
        Richte2(k, z);
        var vorher = Stand(k); int ich = k.Spieler;
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var ende = new DateOnly(1963 + jahre, 1, 1); int jahr = 1963, figuren = 1;
        var gestern = new List<string>();
        void Schreibe() => File.WriteAllText(nach, JsonSerializer.Serialize(new { saat, bis = k.Heute.ToString("yyyy-MM-dd"), texte = alle, aenderungen = aend }, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        try
        {
            while (k.Heute < ende && uhr.Elapsed.TotalMinutes < 17)
            {
                heute.Clear();
                k.Weiter(1);
                if (!k.SpielerLebt)
                {
                    if (k.Heute >= ende) break;
                    k = Weiterspielen.MitNeuem(k.Kern, NeuerKletterer.Gewuerfelt(k.Kern.Anlage, k.Kern.Kartei, k.Kern.Wuerfel, k.Heute.Year).Fertig(k.Kern.Kartei, k.Kern.Wuerfel)); Horche(k); Richte2(k, z); ich = k.Spieler; vorher = Stand(k); figuren++; continue;
                }
                Vergleiche(); 
                foreach (var f in k.Fragen.Offen.ToArray()) if (k.SpielerLebt && k.Fragen.Finde(f.Nr) is not null)
                { heute.Clear(); heute.Add(f.Text.Schluessel); int wahl = z.Next(3) == 0 ? z.Next(f.Antworten.Count) : f.Vorschlag; k.Fragen.Beantworte(f.Nr, wahl); if (Environment.GetEnvironmentVariable("RED_NEU") is not null && f.Art.StartsWith("planung")) Console.WriteLine($"FRAGE {k.Heute:yyyy-MM-dd} {f.Art} von {f.Von}, Antwort {wahl}, {f.Angabe}"); heute.Add("ANTWORT " + f.Antworten[wahl].Schluessel); if (k.SpielerLebt) Vergleiche(); }
                if (k.SpielerLebt && k.Lage == Lebenslage.Zuhause && z.Next(10) == 0) { heute.Clear(); heute.Add("KNOPF"); Ereignisprobe.Druecke(k, z); if (k.SpielerLebt) Vergleiche(); }
                k.Rueckblick.Gelesen();
                if (k.Heute.Year != jahr) { jahr = k.Heute.Year; Schreibe(); Console.WriteLine($"{jahr}: {uhr.Elapsed.TotalSeconds:0} s, Figur {figuren}, {alle.Count} Texte, {aend.Count} Arten"); Console.Out.Flush(); }

                void Vergleiche()
                {
                    var jetzt = Stand(k);
                    var alleWorte = heute.Concat(gestern).ToList();
                    foreach (string art in vorher.Keys.Union(jetzt.Keys).ToArray())
                    {
                        string a = vorher.GetValueOrDefault(art, ""), b = jetzt.GetValueOrDefault(art, "");
                        if (a == b) continue;
                        if (art.StartsWith("#") ) continue;
                        string was = art.Split(':')[0] + (double.TryParse(a, out var x) && double.TryParse(b, out var y) ? (y > x ? " steigt" : " sinkt") : a.Length == 0 ? " neu" : b.Length == 0 ? " weg" : " anders");
                        if (!aend.TryGetValue(was, out var e)) aend[was] = e = new Aenderung();
                        e.zahl++;
                        var worte = heute.Where(s => s != "KNOPF").Distinct().ToArray();
                        if (Environment.GetEnvironmentVariable("RED_NEU") is not null && art.StartsWith("fahrt:") && a.Length == 0 && k.Fahrten.Finde(int.Parse(art[6..])) is { } fn)
                            Console.WriteLine($"NEU {k.Heute:yyyy-MM-dd} {art} von {fn.Von}, Leiter {fn.Leiter}, {fn.Art}, ohne Text {worte.Length == 0}, Knopf {heute.Contains("KNOPF")}, Worte: {string.Join(' ', worte.Take(4))}");
                        if (worte.Length == 0) { e.ohne++; if (e.beispiele.Count < 5) e.beispiele.Add($"saat {saat} {k.Heute:yyyy-MM-dd} {art}: '{a}' -> '{b}'" + (heute.Contains("KNOPF") ? " (nach einem Knopf)" : "") + $" [{k.Lage}]"); }
                        foreach (var s in worte) e.mit[s] = e.mit.GetValueOrDefault(s) + 1;
                    }
                    vorher = jetzt; gestern = heute.ToList();
                }
            }
        }
        catch (Exception e) { Console.WriteLine($"ENDE {k.Heute}: {e}"); }
        Schreibe(); RedMarke.Zeig = null;
        Console.WriteLine($"fertig nach {uhr.Elapsed.TotalSeconds:0} s bis {k.Heute}, {alle.Count} Texte");
    }

    private static readonly string[] Tut = { "training", "klettergarten", "freunde", "familie", "erholung", "schreiben", "vortrag", "interviews", "treffen", "arbeit" };
    static void Richte2(Karrierewelt k, Random z)
    {
        var x = k.Bestand[k.Spieler].Kletterer; for (int i = 0; i < 10; i++) x.Koennen[i] = (byte)Math.Max(x.Koennen[i], 4 + z.Next(4)); if (z.Next(3) == 0) k.Geld.Bekomme(k.Spieler, 30000, Einnahme.Sonstiges);
        foreach (var t in Enum.GetValues<DayOfWeek>()) { string was = Tut[z.Next(Tut.Length)]; k.Kalender.SetzeWochentag(t, new Tagesplan(new Kern.Karriere.Tat(was), was == "freunde" ? null : new Kern.Karriere.Tat("freunde"))); }
    }

    /// <summary>Was den Spieler angeht, als Liste von Angaben.</summary>
    static Dictionary<string, string> Stand(Karrierewelt k)
    {
        var d = new Dictionary<string, string>(StringComparer.Ordinal);
        int ich = k.Spieler; if (!k.SpielerLebt) return d;
        var g = k.Geld; var b = k.Beziehungen; var l = k.Leute; var r = k.Ruhm; var p = k.Planung; var h = g.Haushalt(ich);
        d["beruf"] = g.Beruf(ich); d["lohn"] = g.Lohn(ich).ToString(); d["kontoMinus"] = g.Konto(ich) < 0 ? "im Minus" : "";
        d["wohnung"] = h.Wohnung.ToString(); d["eigenheim"] = h.Eigen ? "eigen" : ""; d["lebensart"] = h.Lebensart.ToString(); d["fahrzeug"] = h.Fahrzeug.ToString(); d["raten"] = h.Raten.ToString(); d["wohnkosten"] = h.Wohnkosten.ToString();
        d["ort"] = k.Bestand[ich].Kletterer.Heimat;
        foreach (var f in Enum.GetValues<Faehigkeit>()) d["koennen:" + f] = Math.Floor(l.Koennen(ich, f)).ToString();
        d["krank"] = l.KrankBis(ich) is { } t && t > k.Heute ? t.ToString("yyyy-MM-dd") : "";
        foreach (var s in l.Dauerschaeden(ich)) d["schaden:" + s] = "da";
        d["partner"] = b is Kern.Karriere.Beziehungen.Beziehungsthema bt && bt.PartnerNummer(ich) > 0 ? bt.PartnerNummer(ich).ToString() : "";
        d["kinder"] = b.KinderVon(ich).Count.ToString();
        foreach (int m in b.Mentoren(ich)) d["mentor:" + m] = "da";
        foreach (int m in b.Schuetzlinge(ich)) d["schuetzling:" + m] = "da";
        foreach (int m in b.Freunde(ich, Freundschaft.EngerFreund)) d["engerfreund:" + m] = "da";
        foreach (int m in b.Rivalen(ich)) d["rivale:" + m] = "da";
        foreach (var v in g.Vertraege(ich)) d["vertrag:" + v] = "da";
        foreach (var v in g.Medienvertraege(ich)) d["medienvertrag:" + v] = "da";
        foreach (var a in g.Ausruestung(ich)) d["ausruestung:" + a.Teil] = (int.TryParse(d.GetValueOrDefault("ausruestung:" + a.Teil, "0"), out var n) ? n + 1 : 1).ToString();
        d["ansehen"] = (Math.Floor(r.Ansehen(ich) / 100) * 100).ToString(); d["ruhm"] = (Math.Floor(r.Ruhm(ich) / 100) * 100).ToString(); d["stand"] = r.Stand(ich).ToString();
        foreach (var bn in r.NachIhmBenannt(ich)) d["benannt:" + bn] = "da";
        foreach (var bu in r.Buecher(ich)) d["buch:" + bu] = "da";
        foreach (var lp in r.Lesungen(ich)) d["lesung:" + lp] = "da";
        d["traum"] = p.Lebenstraum(ich) is { } tr ? tr.Berg + "/" + tr.Route + "/" + tr.Nr : ""; d["bedeutung"] = p.Bedeutung(ich).ToString();
        foreach (var v in p.Ziele(ich)) d["ziel:" + v.Berg + "/" + v.Route + "/" + v.Nr] = "da";
        d["verein"] = k.Expeditionen.Verein(ich);
        foreach (var f in k.Fahrten.Von(ich))
        {
            d["fahrt:" + f.Nr] = f.Stand.ToString();
            d["fahrtleute:" + f.Nr] = string.Join(",", f.Leute.Order()); d["fahrtleiter:" + f.Nr] = f.Leiter.ToString();
            d["fahrtab:" + f.Nr] = f.Abreise.ToString("yyyy-MM-dd"); d["fahrtziel:" + f.Nr] = f.Ziel;
            d["darflos:" + f.Nr] = k.Expeditionen.DarfLos(f.Nr) ? "ja" : "nein";
        }
        return d;
    }
}
