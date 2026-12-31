using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;

namespace Red5;

/// <summary>Auf einer Etappe abwärts trennt sich einer (so wie beim Helfen oder beim Boten). Wo steht er am Abend?</summary>
public static class Teilen
{
    public static void Lauf(int ab, int zahl, bool alles)
    {
        int abwaerts = 0, getrennt = 0, falsch = 0, natur = 0, naturFalsch = 0; var uhr = System.Diagnostics.Stopwatch.StartNew();
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 900 && falsch + naturFalsch < 8; nr++)
        {
            var r = new Random(nr * 31 + 5);
            using var k = Summen.Kern(nr, r, out string was); if (was is null) continue;
            var x = k.Expedition; int tage = 0; bool erzwingen = !alles && nr % 2 == 0;
            while (x.Stand == Expeditionsstand.Laeuft && tage++ < 120 && k.Expedition is not null)
            {
                if (x.LagerFrage is { } f) { x.Waehle(f.Lager, f.Wege[r.Next(f.Wege.Count)]); continue; }
                var plan = x.Vorschlag().ToList(); var extra = new List<int>(); var soll = new Dictionary<int, (int Von, int Nach)>(); bool jetztAbwaerts = false; List<int> erz = null;
                if (k.BeginneEtappe(plan) is { } t)
                {
                    var g0 = t.Gruppen[0]; var ich = plan.First(a => g0.Leute.Any(m => m.Nummer == a.Wer));
                    if (g0.NurHinunter) { abwaerts++; jetztAbwaerts = true; foreach (var m in g0.Leute) soll[m.Nummer] = (ich.Von, ich.Nach); }
                    t.Spielweise = Spielweise.Selbst; int n = 0; bool geteilt = false;
                    while (!k.Bergtour.Fertig && n++ < 20000)
                    {
                        t = k.Bergtour;
                        if (jetztAbwaerts && erzwingen && !geteilt && t.Gruppen[0].Leute.Count(m => m.Lebt) > 1 && t.Gruppen[0].Stelle > 0)
                        {
                            var mit = t.Gruppen[0].Leute.Last(m => m.Lebt && !m.Spieler);
                            var spalte = typeof(Bergtour).GetMethod("Spalte", BindingFlags.NonPublic | BindingFlags.Instance);
                            spalte.Invoke(t, new object[] { t.Gruppen[0], new List<Mitglied> { mit } }); geteilt = true; getrennt++; erz = new() { mit.Nummer };
                        }
                        if (t.Frage is { } q) t.Antworte(alles && r.Next(3) == 0 ? r.Next(q.Moeglich.Count) : q.Rat.Nr); else if (t.Notfrage is { } nf) t.AntworteNotfall(alles && r.Next(2) == 0 ? r.Next(nf.Moeglich.Count) : nf.Rat); else t.Schritt();
                    }
                }
                var bericht = k.Bergtour is { } bt ? string.Join(" ", bt.Gruppen.Select(g => $"[{string.Join(",", g.Leute.Select(m => m.Nummer + (m.Lebt ? "" : "+")))} {g.Stand} NurHinunter={g.NurHinunter} Abwaerts={g.Abwaerts}]")) : "";
                var tour = k.Bergtour;
                k.RechneTag(plan);
                if (k.Expedition is null) break;
                if (!jetztAbwaerts) continue;
                // Wer abwärts losging und lebt, gehört am Abend nicht mehr über das Ziel
                foreach (var (w, z) in soll)
                {
                    var l = x.Von(w); if (!l.M.Lebt) continue; var g = tour.Gruppen.First(q => q.Leute.Any(m => m.Nummer == w));
                    bool unten = g.Stand is Gruppenstand.AmZiel or Gruppenstand.Unten; if (!unten || l.Wo <= z.Nach) continue;
                    bool erzwungen = erz?.Contains(w) == true; if (erzwungen) falsch++; else { if (g.Nr == 0) continue; naturFalsch++; }
                    Console.WriteLine($"Saat {nr} {was} Tag {x.TagNr}: Figur {w} ging von Lager {z.Von} nach {z.Nach}, {(erzwungen ? "von Hand getrennt" : "im Spiel getrennt")}, Gruppe {g.Stand}, steht am Abend in Lager {l.Wo}. Gruppen: {bericht}");
                }
                natur += tour.Gruppen.Count > (erz is null ? 1 : 2) ? 1 : 0;
            }
        }
        Console.WriteLine($"{abwaerts} Etappen abwärts, {getrennt} von Hand getrennt, davon {falsch} am falschen Ort, {natur} mit Trennung im Spiel, davon {naturFalsch} am falschen Ort, {uhr.Elapsed.TotalSeconds:0} s");
    }
}
