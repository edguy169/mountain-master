using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Bewegung;

/// <summary>Prüft den Weg hinunter für alle Routen aller Karten und für neue Linien (FIX-13, Merkliste 50). Kein Teil der gewöhnlichen Prüfungen, weil dafür alle Karten geladen werden.</summary>
public static class Abstiegsprobe
{
    /// <param name="Hinauf">Höhenmeter, die es auf dem Weg hinunter wieder hinaufgeht.</param>
    /// <param name="Muss">So viel davon geht nicht anders: der Weg mit den wenigsten Höhenmetern hinauf.</param>
    public sealed record Zeile(string Karte, string Route, int Wert, double Auf, double Ab, double Hinauf, double Eigen, double EigenHinauf, double Seil, string Wie, string Ende);

    public static double Stunden(Weg w, bool ab = false) => w.Stellen.Sum(s => ab && s.Klettern && s.ZumAbseilen ? Math.Abs(s.Hoehenmeter) / 150 * 60 : s.Minuten) / 60;
    /// <summary>Alles, was es am Stück mindestens 30 m hinaufgeht. Kleine Wellen zählen nicht.</summary>
    public static double Hinauf(Gelaende g, Weg w)
    {
        double summe = 0, tief = g.Z[w.Stellen[0].FeldVon], hoch = tief; void Zu() { if (hoch - tief >= 30) summe += hoch - tief; } foreach (int f in w.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld)) { double z = g.Z[f]; if (z > hoch) hoch = z; else if (z < hoch - 30) { Zu(); tief = hoch = z; } if (z < tief) { Zu(); tief = hoch = z; } } Zu(); return summe;
    }
    public static Zeile Eine(Spielkern k, Weg auf, Weg ab, string name, int wert, int gipfel)
    {
        var g = k.Gelaende!; int ende = ab.Stellen[^1].FeldBis, start = auf.Stellen[0].FeldVon; double seil = ab.Stellen.Where(s => s.Klettern && s.Hoehenmeter < 0).Sum(s => -s.Hoehenmeter);
        return new(g.Ordner, name, wert, Stunden(auf), Stunden(ab, true), Hinauf(g, ab), Stunden(auf.Hinunter(), true), Hinauf(g, auf.Hinunter()), seil, ab.Route is { } r ? r.Id == auf.Route?.Id ? "eigen" : "bekannt" : ab.Stellen[0].Linie == "abstieg" ? "gemischt" : "eigen", ende == start ? "Start" : Abstiegssuche.Talorte(g).Contains(ende) ? "Tal" : "sonst");
    }

    /// <summary>Ist der Weg hinunter auf dem Etappenblatt derselbe wie auf der Karte? Sonst gingen ferne Touren anders aus.</summary>
    public static (int Alle, int Anders) Blatt(string karte, int jahr, TextWriter aus)
    {
        using var haupt = KletterHilfe.Neu(1); if (!haupt.Betrete(karte).Ok) throw new PruefungFaelltAus(karte + " liegt nicht daneben"); haupt.BaueWelt(jahr, 1); var b = Kern.Karriere.Fern.Blattregal.Von(haupt).Hole(karte); using var k = Karriere.Fern.Vergleich.FuerBlatt(haupt, b, jahr, 1); int n = 0, anders = 0;
        foreach (var r in k.Gelaende!.Routen.Where(r => r.Felder.Length > 1 && k.Welt!.Jahr.Kennt(r.Nr)))
        {
            if (haupt.Gelaende!.Route(r.Id) is not { } nah) continue; (Weg Auf, Weg Ab) W(Spielkern q, Kern.Route x) => ((Weg, Weg))Karriere.Fix11.Innen.Rufe(q, "Wege", Kern.Linien.Linie.Aus(x), true)!; Weg da, dort; try { da = W(haupt, nah).Ab; dort = W(k, r).Ab; } catch (Exception e) { aus.WriteLine($"FEHLER {r.Id} {e.Message}"); anders++; n++; continue; } n++;
            var (g, h) = (haupt.Gelaende!, k.Gelaende!); double um = Math.Abs(Stunden(da, true) - Stunden(dort, true)), ende = Math.Abs(g.Z[da.Stellen[^1].FeldBis] - h.Z[dort.Stellen[^1].FeldBis]); if (um > .1 || ende > 5) { anders++; { int[] F(Weg w) => w.Stellen.SelectMany(q => q.Glieder).Select(q => q.Feld).ToArray(); var (x1, x2) = (F(da), F(dort).Select(f => b.AufKarte[f]).ToArray()); int i = 0; while (i < x1.Length && i < x2.Length && x1[i] == x2[i]) i++; var drin = b.AufKarte.ToHashSet(); aus.WriteLine($"   {x1.Length} und {x2.Length} Felder, gleich bis {i} ({(i < x1.Length ? g.Z[x1[i]] : 0):0} m), auf dem Blatt fehlen {x1.Count(f => !drin.Contains(f))}; am Stück {da.Stellen.Count}/{dort.Stellen.Count} Stellen, Linie {da.Stellen[0].Linie}/{dort.Stellen[0].Linie}, Gipfelstück {W(haupt, nah).Auf.Dazu.Length}/{W(k, r).Auf.Dazu.Length}"); } aus.WriteLine($"ANDERS {r.Id}: Karte {Stunden(da, true):0.0} h bis {g.Z[da.Stellen[^1].FeldBis]:0} m, Blatt {Stunden(dort, true):0.0} h bis {h.Z[dort.Stellen[^1].FeldBis]:0} m"); }
        }
        aus.WriteLine($"{karte}: {anders} von {n} anders"); return (n, anders);
    }

    public static void Lauf(string nur, int jahr, TextWriter aus)
    {
        var w = Ort.Wurzel(); var alle = Karten.Ordner(w).SelectMany(Directory.GetDirectories).Select(x => Path.GetFileName(x)!).Where(x => x.StartsWith("massiv_") && !x.StartsWith("massiv_probe")).Distinct().Order(StringComparer.Ordinal).Where(x => nur.Length == 0 || nur.Split(',').Any(x.Contains)).ToArray(); int n = 0, schlecht = 0; var uhr = System.Diagnostics.Stopwatch.StartNew();
        foreach (string karte in alle)
        {
            try
            {
                using var k = KletterHilfe.Neu(1); if (!k.Betrete(karte).Ok) { aus.WriteLine($"FEHLT|{karte}"); continue; } k.BaueWelt(jahr, 1); var g = k.Gelaende!;
                foreach (var r in g.Routen.Where(r => r.Felder.Length > 1 && k.Welt!.Jahr.Kennt(r.Nr)))
                {
                    var (auf, ab) = ((Weg, Weg))Karriere.Fix11.Innen.Rufe(k, "Wege", Kern.Linien.Linie.Aus(r), true)!; var z = Eine(k, auf, ab, r.Id, Math.Max(r.WertFels, r.WertEis), 0); n++; aus.WriteLine(string.Join("|", "R", z.Karte, z.Route, z.Wert, z.Auf.ToString("0.0"), z.Ab.ToString("0.0"), z.Hinauf.ToString("0"), z.Eigen.ToString("0.0"), z.EigenHinauf.ToString("0"), z.Seil.ToString("0"), z.Wie, z.Ende)); if (z.Hinauf > z.EigenHinauf + 100 || z.Ab > z.Eigen * 1.25) schlecht++;
                }
            }
            catch (Exception e) { aus.WriteLine($"FEHLER|{karte}|{e.GetType().Name} {e.Message}"); }
            aus.Flush(); GC.Collect();
        }
        aus.WriteLine($"{n} Routen auf {alle.Length} Karten, {schlecht} zum Ansehen, {uhr.Elapsed.TotalSeconds:0} s");
    }
}

public static class Abstiegszeiger
{
    /// <summary>Jede Route, die nicht genau auf dem Gipfel endet, zu dem sie gehört (Funde 14 und 15).</summary>
    public static void Enden(TextWriter aus)
    {
        foreach (string karte in Karten.Ordner(Ort.Wurzel()).SelectMany(Directory.GetDirectories).Select(x => Path.GetFileName(x)!).Where(x => x.StartsWith("massiv_") && !x.StartsWith("massiv_probe")).Distinct().Order(StringComparer.Ordinal))
        {
            using var k = KletterHilfe.Neu(1); if (!k.Betrete(karte).Ok) continue; k.BaueWelt(2020, 1); var g = k.Gelaende!; var buch = k.Tourwertung.Buch;
            foreach (var r in g.Routen.Where(r => r.Felder.Length > 1 && !r.Versuch))
            {
                var weg = Weg.Auf(g, r, k.Unterwegs.Regeln); var o = k.ZumGipfel(weg); var ziele = buch.GipfelZu(r.Ziel); int e = r.Felder[^1]; double dz = ziele.Count == 0 ? double.NaN : ziele.Select(x => g.Z[g.Orte[x].Feld] - (double)g.Z[e]).MinBy(Math.Abs);
                bool genau = g.OrteAmFeld(e).Any(x => g.Orte[x].Art == "gipfel"); double m = 0; if (o is not null) for (int i = 1; i < o.Felder.Length; i++) m += Math.Sqrt(Math.Pow((double)g.X[o.Felder[i]] - g.X[o.Felder[i - 1]], 2) + Math.Pow((double)g.Y[o.Felder[i]] - g.Y[o.Felder[i - 1]], 2));
                aus.WriteLine($"{(o is null ? Kern.Linien.Wandende.Von(g, e, k.Linienplaner.Regeln) == Kern.Linien.Linienende.InDerWand ? "WAND" : "ROUTE" : genau ? "GENAU" : o.Felder.Length > 0 ? "STUECK" : "OBENAUF")}|{karte}|{r.Id}|{dz:0}|{m:0}|{(o is null ? "" : g.Orte[o.Ort].Name)}|{r.LeichtesterWeg}|{Math.Max(r.WertFels, r.WertEis)}|{buch.Ziel(r.Ziel, g.Z[e])?.Ruhm}");
            }
            aus.Flush(); GC.Collect();
        }
    }
    /// <summary>Ziele von Routen, zu denen die Karte keinen Gipfel findet, und was dort stattdessen steht.</summary>
    public static void OhneOrt(TextWriter aus)
    {
        foreach (string karte in Karten.Ordner(Ort.Wurzel()).SelectMany(Directory.GetDirectories).Select(x => Path.GetFileName(x)!).Where(x => x.StartsWith("massiv_") && !x.StartsWith("massiv_probe")).Distinct().Order(StringComparer.Ordinal))
        {
            using var k = KletterHilfe.Neu(1); if (!k.Betrete(karte).Ok) continue; k.BaueWelt(2020, 1); var g = k.Gelaende!; var buch = k.Tourwertung.Buch; var da = g.Gipfel.Select(i => buch.Gipfel(i).Id).ToHashSet();
            foreach (var z in g.Routen.Where(r => r.Felder.Length > 1 && !r.Versuch && !da.Contains(r.Ziel)).GroupBy(r => r.Ziel))
            {
                var a = k.Wertregeln.AngabeZu(z.Key); aus.WriteLine($"{karte[7..]}|{z.Count()}x|{z.Key[^Math.Min(30, z.Key.Length)..]}|{(a is null ? "KEINE ANGABE" : $"{a.Name} {a.Hoehe:0} Ruhm {a.Ruhm}")}|Ausstieg {z.Max(r => g.Z[r.Felder[^1]]):0}|" + string.Join("; ", g.Gipfel.Take(4).Select(i => $"{g.Orte[i].Name} {g.Orte[i].Z:0}")));
            }
            GC.Collect();
        }
    }
    public static void Zeige(string karte, string route, TextWriter aus)
    {
        using var k = KletterHilfe.Neu(1); Ist.Wahr(k.Betrete(karte).Ok, karte); k.BaueWelt(2020, 1); var g = k.Gelaende!; var r = g.Route(route)!; var (auf, ab) = ((Weg, Weg))Karriere.Fix11.Innen.Rufe(k, "Wege", Kern.Linien.Linie.Aus(r), true)!;
        var w = ab.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray(); var eigen = r.Felder.ToHashSet(); int kette = 0; for (int i = 0; i < w.Length; i++) { int f = w[i]; string wer = eigen.Contains(f) ? "eigen" : string.Join(",", g.Routen.Where(x => x.Felder.Contains(f)).Take(2).Select(x => x.Id)); aus.WriteLine($"{i} {f} z {g.Z[f]:0} fels {g.Fels[f]} eis {g.Eis[f]} art {g.Art[f]} gl {g.Gletscher[f]} droht {g.StufeLawine[f]}{g.StufeStein[f]}{g.StufeSerac[f]} {wer}"); kette++; }
        var tal = Abstiegssuche.Talorte(g); int an = w[^1]; aus.WriteLine($"endet auf {g.Z[an]:0} m, x {g.X[an]:0} y {g.Y[an]:0}, Orte dort: {string.Join(", ", g.OrteAmFeld(an).Select(o => g.Orte[o].Art + " " + g.Orte[o].Name))}, Routen ab dort: {string.Join(", ", g.Routen.Where(q => q.Felder.Length > 1 && q.Felder[0] == an).Select(q => q.Id + (q.LeichtesterWeg ? " (leicht)" : "")))}, Rand {g.X.Min():0} {g.X.Max():0} {g.Y.Min():0} {g.Y.Max():0}; {tal.Count} Talfelder, das höchste auf {tal.Max(f => g.Z[f]):0} m");
        aus.WriteLine($"hinauf {r.Felder.Length} Felder, hinunter {w.Length}; jeMeter {k.Unterwegs.Regeln.Abseilen.StundenZuZweit / k.Unterwegs.Regeln.Sichern.SeillaengeM}");
    }
}
