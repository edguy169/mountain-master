using MountainMaster.Kern.Leiten;

namespace Red5;

/// <summary>Der andere Weg zum Routenwechsel: In der Krise wählt der Leiter „andere Route“ (P178).</summary>
public static class Krise
{
    public static void Lauf(int ab, int zahl)
    {
        int fragen = 0, mit = 0, verlust = 0, vermisstLebt = 0, beendet = 0; string bv = null; string b = null; var uhr = System.Diagnostics.Stopwatch.StartNew(); int spiele = 0;
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 450; nr++)
        {
            var r = new Random(nr * 19 + 7);
            try
            {
                using var k = Summen.Kern(nr, r, out string was); if (was is null) continue; spiele++;
                var x = k.Expedition; int tage = 0;
                while (x.Stand == Expeditionsstand.Laeuft && tage++ < 60 && k.Expedition is not null)
                {
                    if (x.LagerFrage is { } f)
                    {
                        fragen++; var w = f.Wege.FirstOrDefault(q => q.Art == Auswegart.AndereRoute);
                        if (w is null) { x.Waehle(f.Lager, f.Wege[0]); continue; }
                        var vor = Summen.Zaehle(k); x.Waehle(f.Lager, w); var n = Summen.Zaehle(k); mit++;
                        if (vor.Essen - n.Essen > .01 || vor.Material - n.Material > .01 || vor.Flaschen - n.Flaschen > .01) { verlust++; b ??= $"Saat {nr} {was} Tag {x.TagNr}: Essen {vor.Essen:0.0}->{n.Essen:0.0}, Flaschen {vor.Flaschen:0.0}->{n.Flaschen:0.0}, Material {vor.Material:0}->{n.Material:0}"; }
                        continue;
                    }
                    if (x.AlleinFrage) { x.GehtAllein(true); continue; }
                    var plan = x.Vorschlag().ToList();
                    if (k.BeginneEtappe(plan) is { } t) { t.Spielweise = MountainMaster.Kern.Entscheiden.Spielweise.Selbst; int n = 0; while (!k.Bergtour.Fertig && n++ < 20000) { t = k.Bergtour; if (t.Frage is { } q) t.Antworte(q.Rat.Nr); else if (t.Notfrage is { } nf) t.AntworteNotfall(nf.Rat); else t.Schritt(); } }
                    k.RechneTag(plan); x.Ereignisse.Clear();
                }
                if (k.Expedition is not null && x.Stand != Expeditionsstand.Laeuft) { beendet++; if (x.Leute.FirstOrDefault(l => l.Vermisst is not null && l.M.Lebt) is { } v) { vermisstLebt++; bv ??= $"Saat {nr} {was} Tag {x.TagNr}: Figur {v.Nummer} am Ende vermisst, lebt, Tot im Körper={k.Koerper(v.Nummer).Tot}"; } }
            }
            catch (Exception ex) { Console.WriteLine($"ROT {nr}: {ex.GetType().Name} {ex.Message}"); }
        }
        Console.WriteLine($"{spiele} Expeditionen, {fragen} Krisenfragen, {mit} mal andere Route gewählt, {verlust} mit verschwundenem Vorrat, {uhr.Elapsed.TotalSeconds:0} s"); Console.WriteLine(b); Console.WriteLine($"{beendet} beendet, {vermisstLebt} davon mit jemandem, der vermisst ist und noch lebt"); Console.WriteLine(bv);
    }
}
