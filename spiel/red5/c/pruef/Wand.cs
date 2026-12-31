using System.Text.Json.Nodes;
using MountainMaster.Kern.Seiten;

namespace Red5;

/// <summary>Mitten in der Wand die Linie ändern (geklickt): Vorschlag oder Umweg nehmen, planen. Bleiben Ort, Leute, Essen, Flaschen, Uhr?</summary>
public static class WandProbe
{
    private sealed class Fertig : Exception { }
    public static void Lauf(int ab, int zahl)
    {
        int versuche = 0, geaendert = 0, anders = 0; var seiten = new SortedDictionary<string, int>(); string b = null; var uhr = System.Diagnostics.Stopwatch.StartNew();
        for (int saat = ab; saat < ab + zahl && uhr.Elapsed.TotalSeconds < 450; saat++)
        {
            using var t = new Zwilling(saat, false); bool drin = false; int warten = new Random(saat).Next(1, 12), n = 0;
            t.Nach = z =>
            {
                var k = z.Kern; if (drin || z.Seite != Seitennamen.AmBerg || k.Expedition is not null || !k.Werte.KannUmplanen || ++n < warten) return; drin = true;
                (int Feld, string Leute, string Essen, string Flaschen, DateTime Uhr, int Weg) Stand() { var g = k.Bergtour!.Gruppen[0]; var alle = k.Bergtour.Gruppen.SelectMany(q => q.Leute).OrderBy(m => m.Nummer).ToList(); return (g.Weg.Stellen[Math.Clamp(g.Stelle, 0, g.Weg.Stellen.Count - 1)].Glieder[0].Feld, string.Join("/", alle.Select(m => m.Nummer)), string.Join("/", alle.Select(m => m.Rationen.ToString("0.00"))), string.Join("/", alle.Select(m => m.Koerper.Sauerstoff.Summe.ToString("0.00"))), g.Jetzt, g.Auf.Stellen.Sum(s => s.Glieder.Length)); }
                var vor = Stand(); versuche++; List<int> Linie() { var o = k.Werte.Tourort!; var l = (MountainMaster.Kern.Linien.Linie)k.Ansicht.GetType().GetMethods((System.Reflection.BindingFlags)52).First(m => m.Name == "LinieAus" && m.GetParameters().Length == 1).Invoke(k.Ansicht, new object[] { o.Linie })!; return l.Felder.ToList(); } var linieVor = Linie(); int gliedVor = k.Werte.Tourort!.Glied; string idVor = k.Werte.Tourort.Linie.Route ?? "eigene"; var seiteVs = ""; var g0 = k.Bergtour!.Gruppen[0]; var wegVor = g0.Weg; int stVor = g0.Stelle;
                z.Klick("seite", ("id", Seitennamen.Planung)); z.Klick("aendern", ("id", "route")); seiten[z.Seite] = seiten.GetValueOrDefault(z.Seite) + 1;
                if (z.Seite != Seitennamen.Linie) throw new Fertig();
                var vs = z.Werte["vorschlaege"]?.AsArray();
                seiteVs = vs is { Count: > 0 } ? $"Vorschlag {vs.Count}" : "Clear+Fertigmachen";
                if (vs is { Count: > 0 }) z.Klick("vorschlag", ("nr", vs[^1]!["nr"]!.DeepClone())); else { void P(string w) { if (Environment.GetEnvironmentVariable("WAND") is null) return; var an = k.Ansicht; var ty = an.GetType(); var fr = ty.GetProperty("Frage", (System.Reflection.BindingFlags)52)!.GetValue(an); var e = (MountainMaster.Kern.Linien.Linie)ty.GetMethod("Entwurf", (System.Reflection.BindingFlags)52)!.Invoke(an, new[] { fr }); var fest = ty.GetField("_fest", (System.Reflection.BindingFlags)52)!.GetValue(an); Console.WriteLine($"  {w}: fester Teil {fest}, Entwurf {(e is null ? "keiner" : $"{e.Felder.Count()} Felder ab {k.Gelaende!.Z[e.Felder.First()]:0} m bis {k.Gelaende.Z[e.Felder.Last()]:0} m")}"); } P("geöffnet"); z.Klick("loeschen"); P("nach Clear"); z.Klick("zu_ende"); P("nach Fertigmachen"); }
                z.Klick("planen");
                var nach = Stand(); if (nach.Weg == vor.Weg && z.Seite == Seitennamen.Linie) throw new Fertig(); geaendert++;
                var g2 = k.Gelaende!; if (Environment.GetEnvironmentVariable("WAND") is not null) Console.WriteLine($"  nachher abwärts={k.Bergtour!.Gruppen[0].Abwaerts}, Auf beginnt {g2.Z[k.Bergtour.Gruppen[0].Auf.Stellen[0].Glieder[0].Feld]:0} m"); double d = Math.Sqrt(Math.Pow(g2.X[vor.Feld] - g2.X[nach.Feld], 2) + Math.Pow(g2.Y[vor.Feld] - g2.Y[nach.Feld], 2));
                if (d > 150 && Environment.GetEnvironmentVariable("WAND") is not null) { List<int> F(MountainMaster.Kern.Bewegung.Weg w) => w.Stellen.SelectMany(q => q.Glieder).Select(q => q.Feld).ToList(); var g1 = k.Bergtour!.Gruppen[0]; var a = F(wegVor); var c = F(g1.Weg); int ia = wegVor.Stellen.Take(stVor).Sum(q => q.Glieder.Length), ic = g1.Weg.Stellen.Take(g1.Stelle).Sum(q => q.Glieder.Length); int gleich = 0; while (gleich < Math.Min(a.Count, c.Count) && a[gleich] == c[gleich]) gleich++; Console.WriteLine($"  vorher Stelle {stVor} Glied {ia} von {a.Count} ({g2.Z[a[ia]]:0} m), nachher Stelle {g1.Stelle} Glied {ic} von {c.Count} ({g2.Z[c[ic]]:0} m), Knopf {seiteVs}; Linie vorher {idVor}, {linieVor.Count} Felder ab {g2.Z[linieVor[0]]:0} m, gegangen {gliedVor}, Linie nachher {Linie().Count} Felder ab {g2.Z[Linie()[0]]:0} m, gemeinsamer Anfang Linie {linieVor.Zip(Linie()).TakeWhile(p => p.First == p.Second).Count()}; alter Gehweg zu alter Linie gemeinsamer Anfang {a.Zip(linieVor).TakeWhile(p => p.First == p.Second).Count()}; die ersten {gleich} Glieder gleich, alter Ort im neuen Weg: {c.IndexOf(a[ia])}");
                    double M(int p, int q) => Math.Sqrt(Math.Pow(g2.X[p] - g2.X[q], 2) + Math.Pow(g2.Y[p] - g2.Y[q], 2));
                    int bisher = 0, st = 0; for (int i = 0; i < g1.Weg.Stellen.Count && bisher <= ia; i++) { st = i; bisher += g1.Weg.Stellen[i].Glieder.Length; } int gesetzt = g1.Weg.Stellen[st].Glieder[0].Feld;
                    Console.WriteLine($"  Start alt {g2.Z[a[0]]:0} m, Start neu {g2.Z[c[0]]:0} m, {M(a[0], c[0]):0} m auseinander; beim Umlenken gesetzt auf Stelle {st} ({g2.Z[gesetzt]:0} m), {M(gesetzt, a[ia]):0} m vom alten Ort; alte Linie und neue Linie: {a.Intersect(c).Count()} gemeinsame Felder"); }
                if (d > 150 || vor.Leute != nach.Leute || vor.Essen != nach.Essen || vor.Flaschen != nach.Flaschen || nach.Uhr < vor.Uhr) { anders++; b ??= $"Saat {saat}: Ort {d:0} m weg, Leute {vor.Leute} -> {nach.Leute}, Essen {vor.Essen} -> {nach.Essen}, Flaschen {vor.Flaschen} -> {nach.Flaschen}, Uhr {vor.Uhr:HH:mm} -> {nach.Uhr:HH:mm}"; }
                throw new Fertig();
            };
            try { t.Spiele(); } catch (Fertig) { } catch (Exception ex) { if (!ex.Message.StartsWith("profil/")) Console.WriteLine($"Saat {saat}: {ex.GetType().Name} {ex.Message.Split('\n')[0]}"); }
        }
        Console.WriteLine($"{versuche} mal am Berg Planung geöffnet ({string.Join(", ", seiten.Select(p => p.Key + " " + p.Value))}), {geaendert} mal umgeplant, {anders} mit Abweichung, {uhr.Elapsed.TotalSeconds:0} s"); Console.WriteLine(b);
    }
}
