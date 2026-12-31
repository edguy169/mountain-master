using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Tests.Abenteuer;

/// <summary>Rechnet Abenteuer ohne Spieler: viele Läufe als Tabelle zum Vergleich mit echten Zeiten, oder einen als Text (Auftrag S8.1).</summary>
internal static class Abenteuerlauf
{
    public const int Leute = 4;
    public sealed record Ergebnis(int Tage, int AmZiel, int Tote, int Gerettet, double Sturmtage, double Pausen, double KmAmTag, string Ende, IReadOnlyList<Kern.Todesursache> Ursachen, double WeitesterKm);

    public static void BrauchtKarten(Spielkern k) { if (k.Abenteuerliste.Count < 20) throw new PruefungFaelltAus($"die Karten der Abenteuer liegen nur in mountain-master-maps, hier sind {k.Abenteuerliste.Count} von 20 da"); }
    public static Mitglied[] Team(Spielkern k, int koennen, int leute, int jahr, bool spieler = false) => Enumerable.Range(0, leute).Select(i => k.AbenteuerMitglied(k.Kartei.Nimm(new Kern.Kletterer { Vorname = "ABCDEFGH"[i].ToString(), Nachname = "Probe", Geburtstag = new DateOnly(jahr - 30, 1, 1), Koennen = Enumerable.Repeat((byte)koennen, 10).ToArray() }).Nummer, spieler && i == 0)).ToArray();

    /// <summary>Ein Abenteuer von Anfang bis Ende, die Wahl der Leute liegt bei ihnen.</summary>
    public static Kern.Abenteuer.Abenteuer Starte(Spielkern k, string ziel, int koennen, int nr, int? jahr = null, int leute = Leute, bool spieler = false)
    {
        var a = k.Abenteuerregeln.Angabe(ziel); int j = jahr ?? a.VergleichJahr; return k.BeginneAbenteuer(ziel, Abenteuerregeln.Los(a, j).AddDays(nr % 11 - 5), Team(k, koennen, leute, j, spieler), saat: 1000 + nr);
    }
    public static Ergebnis Lauf(Spielkern k, string ziel, int koennen, int nr)
    {
        var t = Starte(k, ziel, koennen, nr); double sturm = 0, pausen = 0, km = 0, weit = 0; int gehtage = 0, vorher = -1; while (!t.Fertig && t.TagNr < 3000) { t.Tag(); if (t.TagNr == vorher) throw new PruefungFehlt("der Tag geht nicht vorbei"); vorher = t.TagNr; var g = t.Tage[^1]; if (g.Tat == Abenteuertat.Aussitzen) sturm++; else if (g.Tat == Abenteuertat.Pause) pausen++; else { gehtage++; km += Math.Abs(g.BisKm - g.VonKm); } weit = Math.Max(weit, g.BisKm); t.Ereignisse.Clear(); }
        var alle = t.Gruppen.SelectMany(g => g.Leute).ToArray(); return new(t.TagNr - 1, t.AmZiel.Count, alle.Count(l => !l.Lebt), t.Gruppen.Where(g => g.Stand == Abenteuerstand.Gerettet).Sum(g => g.Lebende.Count()), sturm, pausen, km / Math.Max(1, gehtage), t.Fertig ? t.Gruppen[0].Stand.ToString() : "Offen", alle.Where(l => !l.Lebt).Select(l => l.Koerper.Ursache).ToArray(), weit);
    }

    public static int Befehl(TextWriter aus, string nur, int zahl, int koennen, int? saat, bool text, bool genau = false)
    {
        using var k = KletterHilfe.Neu(7); BrauchtKarten(k); var uhr = System.Diagnostics.Stopwatch.StartNew(); if (!text) aus.WriteLine("Abenteuer | Können | Tage Mitte (von bis) | echt | am Ziel % | Tote je 100 | gerettet % | Sturm | Pausen | km am Tag");
        foreach (var a in k.Abenteuerregeln.Alle.Where(a => a.Kurz.Contains(nur)))
            foreach (int p in koennen > 0 ? new[] { koennen } : new[] { 5, 8 })
            {
                if (text) { Text(aus, k, a, p, saat ?? 1, genau); continue; }
                var e = Enumerable.Range(saat ?? 0, saat is null ? zahl : 1).Select(n => Lauf(k, a.Ziel, p, n)).ToArray(); var da = e.Where(x => x.AmZiel > 0).Select(x => x.Tage).Order().ToArray(); string M(double x) => x.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture); double n = e.Length * Leute;
                aus.WriteLine($"{a.Kurz} | {p} | {(da.Length == 0 ? "-" : $"{da[da.Length / 2]} ({da[da.Length / 20]} bis {da[da.Length * 19 / 20]})")} | {(a.VergleichTage is { } v ? $"{M(v.Von)} bis {M(v.Bis)}" : "-")} | {M(100 * e.Sum(x => x.AmZiel) / n)} | {M(100 * e.Sum(x => x.Tote) / n)} | {M(100 * e.Sum(x => x.Gerettet) / n)} | {M(e.Average(x => x.Sturmtage))} | {M(e.Average(x => x.Pausen))} | {M(e.Average(x => x.KmAmTag))} | {string.Join(", ", e.GroupBy(x => x.Ende).Select(g => g.Key + " " + g.Count()))} | {string.Join(", ", e.SelectMany(x => x.Ursachen).GroupBy(x => x).Select(g => g.Key + " " + g.Count()))} | {uhr.Elapsed.TotalSeconds:0} s"); aus.Flush();
            }
        return 0;
    }

    /// <summary>Wie das Wetter in der üblichen Zeit an drei Punkten der Route ist, zum Vergleich mit echten Werten.</summary>
    public static int Klima(TextWriter aus)
    {
        using var k = KletterHilfe.Neu(7); BrauchtKarten(k); foreach (var a in k.Abenteuerregeln.Alle) { var karte = k.Abenteuerkarte(a.Ziel); var t = Starte(k, a.Ziel, 5, 0); aus.Write(a.Kurz + " " + t.Wetter.Zone); foreach (double km in new[] { 0, karte.LaengeKm / 2, karte.LaengeKm }) { double g = 0, s = 0, neb = 0; int n = 0; for (int j = 1963; j < 1983; j++) for (int d = 0; d < 60; d++) { var w = t.Wetter.Am(Abenteuerregeln.Los(a, j).AddDays(d), karte.Hoehe(km)); n++; g += w.GradMax; if (w.Sturm) s++; if (w.Schritte[1].Nebel) neb++; } aus.Write($" | {karte.Hoehe(km):0} m {g / n:0.0} Grad, Sturm {100 * s / n:0} %, Nebel {100 * neb / n:0} %"); } aus.WriteLine(); } return 0;
    }

    /// <summary>Welche Ereignisse vorkommen, wie oft, und für welche es noch keinen passenden Satz gibt.</summary>
    public static int Saetze(TextWriter aus, int zahl)
    {
        using var k = KletterHilfe.Neu(7); BrauchtKarten(k); var n = new SortedDictionary<string, (int Mal, int Ohne)>(StringComparer.Ordinal); foreach (var a in k.Abenteuerregeln.Alle) for (int i = 0; i < zahl; i++) { var t = Starte(k, a.Ziel, 4 + i % 3 * 2, i, i % 2 == 0 ? 1963 : null, 1 + i % 4, i % 5 == 0); var sagt = new Abenteuererzaehler(k, t); while (!t.Fertig) { if (t.Frage is { } f) t.Antworte(f.Rat); else t.Tag(); foreach (var e in t.Ereignisse) { var x = n.GetValueOrDefault(e.Kennung); n[e.Kennung] = (x.Mal + 1, x.Ohne + (sagt.Satz(e) is null ? 1 : 0)); } t.Ereignisse.Clear(); } }
        foreach (var (was, x) in n) aus.WriteLine($"{was} | {x.Mal} | {x.Ohne}"); return 0;
    }

    /// <summary>Ein ganzes Abenteuer als Text. Sätze gibt es bisher nur für die Ereignisse vom Berg, für die anderen steht in Klammern, was dort hinkommt.</summary>
    public static void Text(TextWriter aus, Spielkern k, Abenteuerangabe a, int koennen, int nr, bool genau = false)
    {
        var t = Starte(k, a.Ziel, koennen, nr); aus.WriteLine($"# {t.Karte.Name}, Können {koennen}, {Math.Round(t.Karte.LaengeKm)} km, los am {t.Beginn:dd.MM.yyyy}"); var sagt = new Abenteuererzaehler(k, t); int ruhig = 0; double kmRuhig = 0;
        void Leise() { if (ruhig > 0) aus.WriteLine($"  {ruhig} ruhige Tage, {Math.Round(kmRuhig)} km"); ruhig = 0; kmRuhig = 0; }
        while (!t.Fertig)
        {
            int tag = t.TagNr; if (tag > 1) t.Ereignisse.Clear(); if (tag == 1) aus.WriteLine($"  {t.Gruppen[0].Leute.Count} Leute, {Math.Round(t.Gruppen[0].Rationen)} Rationen, {Math.Round(t.Gruppen[0].Wasser)} kg Wasser, {t.Gruppen[0].Kamele} Kamele, Nachschub an {t.Gruppen[0].Nachschub.Count} Orten"); t.Tag(); var g = t.Tage[^1]; var laut = t.Ereignisse.Where(e => !Kern.Abenteuer.Abenteuer.IstRuhig(e.Kennung)).ToArray(); if (laut.Length == 0) { ruhig++; kmRuhig += Math.Abs(g.BisKm - g.VonKm); continue; }
            Leise(); aus.WriteLine((genau ? $"({t.Gruppen[0].Rationen:0} Rationen, noch {t.TageBis(t.Gruppen[0], t.Karte.LaengeKm):0} Tage, Energie {string.Join(" ", t.Gruppen[0].Lebende.Select(l => l.Koerper.Energie.ToString("0")))}) " : "") + $"Tag {tag}, km {Math.Round(g.BisKm)}, {g.Tat}: " + string.Join(" ", laut.Select(e => sagt.Satz(e) ?? Abenteuertext.Satz(k, t, e))));
        }
        Leise(); aus.WriteLine($"Ende nach {t.TagNr - 1} Tagen: " + string.Join(", ", t.Gruppen.Select(g => $"{g.Stand} {g.Lebende.Count()} von {g.Leute.Count}"))); foreach (var w in k.BeendeAbenteuer()) aus.WriteLine($"  {k.Kartei[w.Kletterer].Name}: Ansehen {w.Ansehen:0}, Ruhm {w.Ruhm:0}, " + string.Join(", ", w.Leistungen[0].Gipfel[0].Rekorde.Select(r => $"{r.Art} {r.Stufe} mal {r.Mal}"))); aus.WriteLine();
    }
}
