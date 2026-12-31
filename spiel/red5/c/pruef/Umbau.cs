using MountainMaster.Kern;
using MountainMaster.Kern.Leiten;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace Red5;

/// <summary>Route wechseln, während schon etwas am Berg steht (P171): vorher und nachher Leute und Vorräte zählen.</summary>
public static class Umbau
{
    public static void Lauf(int ab, int zahl)
    {
        int proben = 0, ging = 0, mitVerlust = 0, leuteRunter = 0, leuteGezaehlt = 0, rueck = 0, rot = 0; double essenWeg = 0, flWeg = 0, matWeg = 0; int medWeg = 0, fremderStart = 0, rueckVerlust = 0; string beispiel3 = null, beispiel4 = null; double weit = 0; string beispiel = null, beispiel2 = null;
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 900; nr++)
        {
            var r = new Random(nr * 13 + 1);
            try
            {
                using var k = Summen.Kern(nr, r, out string was); if (was is null) continue;
                var x = k.Expedition; int tage = 0, stopp = 4 + r.Next(30);
                while (x.Stand == Expeditionsstand.Laeuft && tage++ < stopp && k.Expedition is not null)
                {
                    if (x.LagerFrage is { } f) { x.Waehle(f.Lager, f.Wege[0]); continue; }
                    var plan = x.Vorschlag().ToList();
                    if (k.BeginneEtappe(plan) is { } t) { t.Spielweise = MountainMaster.Kern.Entscheiden.Spielweise.Selbst; int n = 0; while (!k.Bergtour.Fertig && n++ < 20000) { t = k.Bergtour; if (t.Frage is { } q) t.Antworte(q.Rat.Nr); else if (t.Notfrage is { } nf) t.AntworteNotfall(nf.Rat); else t.Schritt(); } }
                    k.RechneTag(plan); if (k.Expedition is null) break; x.Ereignisse.Clear();
                }
                if (k.Expedition is null || x.Stand != Expeditionsstand.Laeuft || x.ZiehtAb || x.Angriff is not null || x.LagerFrage is not null || !x.Lager.Skip(1).Any(l => l.Steht)) continue;
                // Nur Routen, die das Spiel zur Wahl stellt: zum selben Gipfel, in diesem Jahr bekannt, mit Linie
                var felder = x.Lager.Skip(1).Select(l => l.Feld).ToList();
                var jetzige = k.Gelaende.Routen.Select((q, i) => (q, i)).Where(p => felder.All(p.q.Felder.Contains)).Select(p => p.q).FirstOrDefault(); if (jetzige is null) continue;
                var andere = k.Gelaende.RoutenAmZiel(jetzige.Ziel).Select(i => k.Gelaende.Routen[i]).Where(q => q.Id != jetzige.Id && !q.OhneLinie && q.GleichWie is null && q.Felder.Length > 1 && k.Welt!.Jahr.Kennt(q.Nr)).ToList();
                if (andere.Count == 0) continue;
                (int Wo, bool Da)[] orte = x.Leute.Select(l => (l.Wo, l.Da)).ToArray(); var felderVor = x.Leute.Select(l => x.Lager[l.Wo].Feld).ToArray();
                var vor = Summen.Zaehle(k); var lagerVor = x.Lager.Select(l => (l.Feld, l.Rationen, l.Flaschen, l.MaterialKg, l.Medizin, l.Steht)).ToArray();
                var neu = andere[r.Next(andere.Count)]; proben++;
                if (!k.BaueUm(x, Linie.Aus(neu))) continue; ging++;
                var nach = Summen.Zaehle(k);
                double e = vor.Essen - nach.Essen, fl = vor.Flaschen - nach.Flaschen, m = vor.Material - nach.Material; int med = vor.Medizin - nach.Medizin;
                if (e > .01 || fl > .01 || m > .01 || med > 0)
                {
                    mitVerlust++; essenWeg += Math.Max(0, e); flWeg += Math.Max(0, fl); matWeg += Math.Max(0, m); medWeg += Math.Max(0, med);
                    beispiel ??= $"Saat {nr} {was} Tag {x.TagNr} neue Route {neu.Id}: Essen {vor.Essen:0.0}->{nach.Essen:0.0}, Flaschen {vor.Flaschen:0.0}->{nach.Flaschen:0.0}, Material {vor.Material:0}->{nach.Material:0}, Medizin {vor.Medizin}->{nach.Medizin}";
                }
                int baubarVor = lagerVor.Skip(1).Count(l => l.Steht); string andererStart = neu.Felder[0] == jetzige.Felder[0] ? "" : " (neue Route beginnt an einem anderen Ort)"; { var gl = k.Gelaende!; int a0 = x.Lager[0].Feld, b0 = neu.Felder[0]; double d = Math.Sqrt(Math.Pow(gl.X[a0] - gl.X[b0], 2) + Math.Pow(gl.Y[a0] - gl.Y[b0], 2)); if (d > 500) { fremderStart++; if (d > weit) { weit = d; beispiel4 = $"Saat {nr} {was} Route {neu.Id}: beginnt {d:0} m (Luftlinie) neben dem Basislager, Höhe dort {gl.Z[b0]:0} m, Basislager {gl.Z[a0]:0} m"; } } }
                var orteNachB = x.Leute.Select(l => l.Wo).ToArray();
                for (int i = 0; i < x.Leute.Count; i++)
                {
                    var l = x.Leute[i]; if (!l.Da || !l.M.Lebt || orte[i].Wo == 0) continue; leuteGezaehlt++;
                    if (x.Lager[l.Wo].Feld != felderVor[i]) { leuteRunter++; beispiel2 ??= $"Saat {nr} {was} Tag {x.TagNr} neue Route {neu.Id}: Figur {l.Nummer} war in Lager {orte[i].Wo} (Feld {felderVor[i]}, {k.Gelaende.Z[felderVor[i]]:0} m), ist sofort in Lager {l.Wo} ({k.Gelaende.Z[x.Lager[l.Wo].Feld]:0} m)"; }
                }
                if (k.BaueUm(x, Linie.Aus(jetzige)))
                {
                    var z = Summen.Zaehle(k); rueck++; int steht = x.Lager.Skip(1).Count(l => l.Steht);
                    if (vor.Essen - z.Essen > .01 || vor.Material - z.Material > .01 || vor.Flaschen - z.Flaschen > .01) { rueckVerlust++; beispiel3 ??= $"Saat {nr} {was} Tag {x.TagNr} {jetzige.Id} -> {neu.Id} -> zurück, kein Tag vergangen{andererStart}: stehende Lager {baubarVor}->{steht}, Essen {vor.Essen:0.0}->{z.Essen:0.0}, Flaschen {vor.Flaschen:0.0}->{z.Flaschen:0.0}, Material {vor.Material:0}->{z.Material:0}"; }
                }
            }
            catch (Exception ex) { rot++; Console.WriteLine($"ROT {nr}: {ex.GetType().Name} {ex.Message} {ex.StackTrace?.Split('\n').FirstOrDefault(z => z.Contains("MountainMaster.Kern."))}"); }
        }
        Console.WriteLine($"{proben} Wechsel versucht, {ging} gingen, {mitVerlust} mit verschwundenem Vorrat (zusammen Essen {essenWeg:0.0} Tagesrationen, Flaschen {flWeg:0.0}, Material {matWeg:0} kg, Medizin {medWeg}), {leuteRunter} von {leuteGezaehlt} Leuten am Berg standen ohne Weg woanders, {rot} mit Fehler, {uhr.Elapsed.TotalSeconds:0} s");
        Console.WriteLine(beispiel); Console.WriteLine(beispiel2); Console.WriteLine($"hin und zurück: {rueck} Proben, {rueckVerlust} mit Verlust; {fremderStart} mal begann die neue Route mehr als 500 m neben dem Basislager"); Console.WriteLine(beispiel4); Console.WriteLine(beispiel3);
    }
}
