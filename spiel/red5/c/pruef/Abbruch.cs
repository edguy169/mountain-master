using MountainMaster.Kern;
using MountainMaster.Kern.Leiten;

namespace Red5;

/// <summary>Expedition abbrechen (Abbrechen/Aufgeben): kommen alle herunter, verschwindet oder entsteht dabei etwas?</summary>
public static class Abbruch
{
    public static void Lauf(int ab, int zahl)
    {
        int proben = 0, ende = 0, haengt = 0, obenGeblieben = 0, mehr = 0, offenVermisst = 0, spaeter = 0, tageMax = 0, liegen = 0, rot = 0, mitTot = 0; string b1 = null, b2 = null, b3 = null;
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 500; nr++)
        {
            var r = new Random(nr * 17 + 5);
            try
            {
                using var k = Summen.Kern(nr, r, out string was); if (was is null) continue;
                var x = k.Expedition;
                void Tag()
                {
                    if (x.LagerFrage is { } f) { x.Waehle(f.Lager, f.Wege[0]); return; }
                    if (x.AlleinFrage) { x.GehtAllein(false); return; }
                    var plan = x.Vorschlag().ToList();
                    if (k.BeginneEtappe(plan) is { } t) { t.Spielweise = MountainMaster.Kern.Entscheiden.Spielweise.Selbst; int n = 0; while (!k.Bergtour.Fertig && n++ < 20000) { t = k.Bergtour; if (t.Frage is { } q) t.Antworte(q.Rat.Nr); else if (t.Notfrage is { } nf) t.AntworteNotfall(nf.Rat); else t.Schritt(); } }
                    k.RechneTag(plan);
                }
                int tage = 0, stopp = 3 + r.Next(35); while (x.Stand == Expeditionsstand.Laeuft && tage++ < stopp && k.Expedition is not null) { Tag(); x.Ereignisse.Clear(); }
                if (k.Expedition is null || x.Stand != Expeditionsstand.Laeuft || x.ZiehtAb) continue;
                proben++; var vor = Summen.Zaehle(k); int oben = x.Da.Count(l => l.Wo > 0);
                x.BrichAb(); int d = 0; var letzter = vor;
                while (k.Expedition is not null && x.Stand == Expeditionsstand.Laeuft && d < 45)
                {
                    Tag(); d++; x.Ereignisse.Clear(); if (k.Expedition is null) break; var s = Summen.Zaehle(k);
                    if (s.Essen > letzter.Essen + .01 || s.Flaschen > letzter.Flaschen + .01 || s.Material > letzter.Material + .01) { mehr++; b3 ??= $"Saat {nr} {was} Abzugstag {d}: Essen {letzter.Essen:0.0}->{s.Essen:0.0}, Flaschen {letzter.Flaschen:0.0}->{s.Flaschen:0.0}, Material {letzter.Material:0}->{s.Material:0}"; }
                    letzter = s;
                }
                tageMax = Math.Max(tageMax, d);
                if (x.Stand == Expeditionsstand.Laeuft) { haengt++; b1 ??= $"Saat {nr} {was}: nach {d} Tagen Abzug noch nicht zu Ende, oben {string.Join(",", x.Da.Where(l => l.Wo > 0).Select(l => $"{l.Nummer}@{l.Wo} lebt={l.M.Lebt}"))}, vermisst {x.Leute.Count(l => l.Vermisst is { Aufgegeben: false })}"; continue; }
                ende++; if (x.Da.Any(l => l.Wo > 0 && l.M.Lebt)) { obenGeblieben++; b2 ??= $"Saat {nr} {was}: zu Ende, aber oben {string.Join(",", x.Da.Where(l => l.Wo > 0).Select(l => $"{l.Nummer}@{l.Wo}"))}"; }
                if (x.Leute.Any(l => l.Vermisst is { Aufgegeben: false })) offenVermisst++;
                if (x.Leute.Any(l => !l.M.Lebt)) mitTot++;
                if (x.Lager.Skip(1).Sum(l => l.Rationen + l.Flaschen + l.MaterialKg) > 0) liegen++;
            }
            catch (Exception ex) { rot++; Console.WriteLine($"ROT {nr}: {ex.GetType().Name} {ex.Message} {ex.StackTrace?.Split('\n').FirstOrDefault(z => z.Contains("MountainMaster.Kern."))}"); }
        }
        Console.WriteLine($"{proben} Abbrüche, {ende} zu Ende gekommen (längstens {tageMax} Tage), {haengt} nach 45 Tagen offen, {obenGeblieben} zu Ende mit Lebenden oben, {offenVermisst} mit offener Suche, {mehr} Tage mit mehr Vorrat als am Vortag, {liegen} mit Vorrat oben liegen geblieben, {mitTot} mit Toten, {rot} mit Fehler, {uhr.Elapsed.TotalSeconds:0} s");
        Console.WriteLine(b1); Console.WriteLine(b2); Console.WriteLine(b3);
    }
}
