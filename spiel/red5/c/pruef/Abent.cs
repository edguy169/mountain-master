using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Tests;
using MountainMaster.Tests.Abenteuer;

namespace Red5;

/// <summary>Abenteuer Tag für Tag: Summen, Leiter, und was beim Teilen der Gruppe mitgeht.</summary>
public static class Abent
{
    public static void Lauf(int ab, int zahl)
    {
        var funde = new SortedDictionary<string, (int Mal, string Wo)>();
        void Fund(string was, string wo) { funde.TryGetValue(was, out var a); funde[was] = (a.Mal + 1, a.Mal == 0 ? wo : a.Wo); }
        int laeufe = 0, tage = 0, teilungen = 0, tote = 0, verirrtGeteilt = 0, rot = 0; var uhr = System.Diagnostics.Stopwatch.StartNew();
        using var k = KletterHilfe.Neu(7); var ziele = k.Abenteuerregeln.Alle.ToArray();
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 900; nr++)
        {
            var a = ziele[nr % ziele.Length]; var r = new Random(nr);
            try
            {
                using var kk = KletterHilfe.Neu(nr);
                var t = Abenteuerlauf.Starte(kk, a.Ziel, 2 + nr % 6, nr, leute: 3 + nr % 5, spieler: true); laeufe++;
                while (!t.Fertig && t.TagNr < 1500)
                {
                    var vor = t.Gruppen.Select(g => (g.Nr, g.Verirrt, g.HalbeRationen, g.KameleOhne, g.Rationen, g.Wasser, g.Kamele, g.Medizin, Zelte: g.Zelte.Count, Leute: g.Leute.Select(l => l.Nummer).ToHashSet())).ToList();
                    if (t.Frage is { } f)
                    {
                        int al = f.Wahlen.Select((x, i) => x.Tat == Abenteuertat.Allein ? i : -1).Max(), wahl = r.Next(f.Wahlen.Count);
                        if (al >= 0 && t.Gruppen[f.Gruppe].Verirrt) { wahl = al; Fund("verirrt wurde „Allein“ angeboten", $"{a.Kurz} Saat {nr} Tag {t.TagNr}"); } else if (wahl == al) wahl = f.Rat;
                        t.Antworte(wahl);
                    }
                    else { int vorTag = t.TagNr; t.Tag(); if (t.TagNr == vorTag && t.Frage is null) { Fund("der Tag geht nicht vorbei", $"{a.Kurz} {nr}"); break; } tage++; }
                    foreach (var neu in t.Gruppen.Skip(vor.Count))
                    {
                        teilungen++;
                        var alt = vor.FirstOrDefault(v => neu.Leute.Any(l => v.Leute.Contains(l.Nummer)));
                        if (alt.Leute is null) continue;
                        if (alt.Verirrt) { verirrtGeteilt++; var rest = t.Gruppen[alt.Nr]; Fund($"natürlich geteilt während verirrt: alte Gruppe verirrt={rest.Verirrt}, neue verirrt={neu.Verirrt}", $"{a.Kurz} Saat {nr} Tag {t.TagNr}"); }
                    }
                    var doppelt = t.Gruppen.SelectMany(g => g.Leute).GroupBy(l => l.Nummer).Where(x => x.Count() > 1).ToArray(); if (doppelt.Length > 0) Fund("Figur in zwei Gruppen", $"{a.Kurz} {nr} Tag {t.TagNr}");
                    foreach (var g in t.Gruppen)
                    {
                        if (!g.Aktiv) continue;
                        if (g.Lebende.Any() && g.Lebende.All(l => l.Nummer != g.Leiter)) Fund("Leiter ist tot oder nicht in der Gruppe", $"{a.Kurz} {nr} Tag {t.TagNr} Gruppe {g.Nr} Leiter {g.Leiter}");
                        if (g.Rationen < -1e-6 || g.Wasser < -1e-6 || g.Kamele < 0 || g.Medizin < 0) Fund("Vorrat unter null", $"{a.Kurz} {nr} Tag {t.TagNr} Essen {g.Rationen:0.0} Wasser {g.Wasser:0.0} Kamele {g.Kamele} Medizin {g.Medizin}");
                        if (g.Mitgenommen.Any(n => g.Leute.All(l => l.Nummer != n))) Fund("mitgenommen wird jemand, der nicht in der Gruppe ist", $"{a.Kurz} {nr} Tag {t.TagNr}");
                    }
                }
                tote += t.Gruppen.SelectMany(g => g.Leute).Count(l => !l.Lebt);

                // Erzwungen: am selben Abenteuer noch einmal, mitten auf dem Weg teilen und alles vergleichen
                using var kz = KletterHilfe.Neu(nr); var u = Abenteuerlauf.Starte(kz, a.Ziel, 2 + nr % 6, nr, leute: 4);
                for (int i = 0; i < 3 + nr % 9 && !u.Fertig; i++) { if (u.Frage is { } f) u.Antworte(0); else u.Tag(); }
                var gr = u.Gruppen.FirstOrDefault(g => g.Aktiv && g.Lebende.Count() >= 3); if (gr is null) continue;
                foreach (var (name, wert) in new (string, object)[] { ("Verirrt", true), ("Verirrtage", 3), ("HalbeRationen", true), ("KameleOhne", 4) }) typeof(Abenteuergruppe).GetProperty(name).SetValue(gr, wert);
                double e0 = gr.Rationen, w0 = gr.Wasser; int k0 = gr.Kamele, m0 = gr.Medizin, z0 = gr.Zelte.Count;
                var wer = gr.Lebende.Where(l => l.Nummer != gr.Leiter).Take(2).ToList();
                var g2 = (Abenteuergruppe)typeof(MountainMaster.Kern.Abenteuer.Abenteuer).GetMethod("Trenne", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(u, new object[] { gr, wer, false });
                if (Math.Abs(g2.Rationen + gr.Rationen - e0) > 1e-6 || Math.Abs(g2.Wasser + gr.Wasser - w0) > 1e-6 || g2.Kamele + gr.Kamele != k0 || g2.Medizin + gr.Medizin != m0 || g2.Zelte.Count + gr.Zelte.Count != z0) Fund("Teilen: Summe stimmt nicht", $"{a.Kurz} {nr}");
                foreach (var p in typeof(Abenteuergruppe).GetProperties().Where(p => p.Name is "Verirrt" or "Verirrtage" or "HalbeRationen" or "KameleOhne" or "Stand" or "Richtung" or "Km" or "AmOrt" or "Sturmtage" or "AusDemDorf" or "HilfeAb"))
                    if (!Equals(p.GetValue(gr), p.GetValue(g2))) Fund($"erzwungen geteilt: {p.Name} geht nicht mit", $"{a.Kurz} Saat {nr}: alt {p.GetValue(gr)}, neu {p.GetValue(g2)}");
            }
            catch (PruefungFaelltAus e) { Console.WriteLine(e.Message); break; }
            catch (Exception e) { rot++; var i = e.InnerException ?? e; Fund($"ROT {i.GetType().Name} {(i.Message.Length > 200 ? i.Message[..200] : i.Message)} @ {i.StackTrace?.Split('\n').FirstOrDefault(z => z.Contains("MountainMaster.Kern."))?.Trim()}", $"{a.Kurz} {nr}"); }
        }
        Console.WriteLine($"{laeufe} Abenteuer, {tage} Tage, {tote} Tote, {teilungen} Teilungen im Lauf ({verirrtGeteilt} davon verirrt), {rot} mit Fehler, {uhr.Elapsed.TotalSeconds:0} s");
        foreach (var (w, x) in funde) Console.WriteLine($"{x.Mal,5} mal  {w}\n           {x.Wo}");
    }
}
