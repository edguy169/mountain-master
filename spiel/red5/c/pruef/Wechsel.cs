using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;

namespace Red5;

/// <summary>Nach jedem Schritt und jedem Tag: Tote führen nicht, stehen an keinem Seil, haben keine Rolle. Wer lebt, ist an einem Ort, der zu seinem Lager passt.</summary>
public static class Wechsel
{
    internal static void Toete(MountainMaster.Kern.Koerper k, List<MountainMaster.Kern.Koerpermeldung> m)
    {
        var st = typeof(MountainMaster.Kern.Koerperregeln).GetMethod("Stirbt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var art = st.GetParameters()[1].ParameterType; st.Invoke(null, new object[] { k, Enum.GetValues(art).GetValue(1), m });
    }

    public static void Lauf(int ab, int zahl)
    {
        var art = new SortedDictionary<string, (int Mal, string Wo)>();
        void Fund(string was, string wo) { art.TryGetValue(was, out var a); art[was] = (a.Mal + 1, a.Mal == 0 ? wo : a.Wo); }
        int laeufe = 0, tageGesamt = 0, schritte = 0, tote = 0, chefTot = 0, fuehrerTot = 0, fehler = 0; var uhr = System.Diagnostics.Stopwatch.StartNew();
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 1000; nr++)
        {
            var r = new Random(nr * 31 + 5);
            try
            {
                using var k = Summen.Kern(nr, r, out string was); if (was is null) continue; laeufe++;
                var x = k.Expedition; int tage = 0;
                while (x.Stand == Expeditionsstand.Laeuft && tage++ < 150 && k.Expedition is not null)
                {
                    tageGesamt++;
                    if (x.LagerFrage is { } f) { x.Waehle(f.Lager, f.Wege[r.Next(f.Wege.Count)]); continue; }
                    if (r.Next(25) == 0 && x.Da.Where(l => !l.M.Spieler && l.M.Lebt).ToArray() is { Length: > 0 } da) Toete((r.Next(2) == 0 && !x.Chef.M.Spieler ? x.Chef : da[r.Next(da.Length)]).M.Koerper, null);
                    var chefVor = x.Chef.Nummer; var plan = x.Vorschlag().ToList();
                    foreach (var a in plan) if (!x.Von(a.Wer).M.Lebt) Fund("Auftrag für Toten", $"Saat {nr} Tag {x.TagNr} Figur {a.Wer}");
                    if (k.BeginneEtappe(plan) is { } t)
                    {
                        t.Spielweise = Spielweise.Selbst; int n = 0;
                        while (!k.Bergtour.Fertig && n++ < 20000)
                        {
                            t = k.Bergtour; schritte++;
                            if (r.Next(150) == 0 && t.Gruppen[0].Leute.Where(m => m.Lebt && !m.Spieler).ToArray() is { Length: > 0 } opfer)
                            {
                                var m = r.Next(2) == 0 && t.Gruppen[0].Fuehrer is { Lebt: true, Spieler: false } fu ? fu : opfer.FirstOrDefault(o => o.Nummer == x.Chef.Nummer) is { } c && r.Next(2) == 0 ? c : opfer[r.Next(opfer.Length)]; Toete(m.Koerper, t.Meldungen);
                            }
                            if (t.Frage is { } q) t.Antworte(r.Next(4) == 0 ? r.Next(q.Moeglich.Count) : q.Rat.Nr); else if (t.Notfrage is { } nf) t.AntworteNotfall(r.Next(2) == 0 ? r.Next(nf.Moeglich.Count) : nf.Rat); else t.Schritt();
                            foreach (var g in t.Gruppen)
                            {
                                if (g.Stand != Gruppenstand.Unterwegs) continue;
                                                                foreach (var s in g.Seile) if (s.Leute.Any(m => !g.Leute.Contains(m))) Fund("am Seil jemand aus anderer Gruppe", $"Saat {nr} {was} Tag {x.TagNr} Gruppe {g.Nr}");
                            }
                            var doppelt = t.Gruppen.SelectMany(g => g.Leute).GroupBy(m => m.Nummer).Where(y => y.Count() > 1).ToArray(); if (doppelt.Length > 0) Fund("Figur in zwei Gruppen", $"Saat {nr} {was} Tag {x.TagNr} Figur {doppelt[0].Key}");
                        }
                    }
                    if (k.Bergtour is { } bt)
                    {
                        foreach (var gg in bt.Verlauf.Gipfel) if (gg.Chef is { } c && !gg.Leute.Contains(c)) Fund("Toter oder Fehlender steht als Führer am Gipfel", $"Saat {nr} {was} Tag {x.TagNr} Führer {c} Leute {string.Join(",", gg.Leute)}");
                        var wann = new Dictionary<int, DateTime>(); foreach (var v in bt.Verlauf.Vorfaelle.Where(v => v.Art == Vorfallart.Tot)) wann[v.Kletterer] = v.Tag.ToDateTime(TimeOnly.MinValue).AddHours(v.Uhr);
                        foreach (var e in bt.Ereignisse) if (e.Kennung is not ("berg.tot" or "berg.gefunden_tot") && e.Beteiligte.Count > 0 && wann.TryGetValue(e.Beteiligte[0], out var z) && e.Tag.ToDateTime(TimeOnly.MinValue).AddHours(e.Uhr) > z.AddHours(.01)) Fund($"Toter meldet sich: {e.Kennung}", $"Saat {nr} {was} Tag {x.TagNr} Figur {e.Beteiligte[0]} tot {z:HH:mm}, Ereignis {e.Uhr:0.0}");
                    }
                    var totVor = x.Leute.Where(l => !l.M.Lebt).Select(l => l.Nummer).ToHashSet();
                    k.RechneTag(plan);
                    if (k.Expedition is null) break;
                    foreach (var e in x.Ereignisse) if (e.Kennung is not ("berg.tot" or "berg.gefunden_tot" or "berg.gefunden") && e.Beteiligte.Count > 0 && totVor.Contains(e.Beteiligte[0]) && e.Tag >= x.Heute.AddDays(-1)) Fund($"Toter im Tagesbericht: {e.Kennung}", $"Saat {nr} {was} Tag {x.TagNr} Figur {e.Beteiligte[0]}");
                    x.Ereignisse.Clear();
                    if (x.Stand != Expeditionsstand.Laeuft) break;
                    if (!x.Von(chefVor).M.Lebt) chefTot++;
                    if (!x.Chef.M.Lebt && x.Da.Any()) Fund("toter Leiter bleibt Leiter", $"Saat {nr} {was} Tag {x.TagNr}");
                    if (x.Da.Any() && (!x.Chef.Da)) Fund("Leiter ist nicht mehr da", $"Saat {nr} {was} Tag {x.TagNr}");
                    foreach (var l in x.Leute)
                    {
                        if (!l.M.Lebt) continue;
                        if (l.Wo < 0 || l.Wo >= x.Lager.Count) Fund("Lager gibt es nicht", $"Saat {nr} {was} Tag {x.TagNr} Figur {l.Nummer} in {l.Wo}");
                        else if (l.Da && l.Wo > 0 && !x.Lager[l.Wo].Steht) Fund("wohnt in Lager, das nicht steht", $"Saat {nr} {was} Tag {x.TagNr} Figur {l.Nummer} in {l.Wo}");
                    }
                }
                tote += x.Leute.Count(l => !l.M.Lebt);
            }
            catch (Exception e) { fehler++; Console.WriteLine($"ROT {nr}: {e.GetType().Name} {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault(z => z.Contains("Kern"))}"); }
        }
        Console.WriteLine($"{laeufe} Expeditionen, {tageGesamt} Tage, {schritte} Schritte am Berg, {tote} Tote, {chefTot} mal der Leiter tot, {fehler} Abstürze, {uhr.Elapsed.TotalSeconds:0} s");
        foreach (var (w, a) in art) Console.WriteLine($"{w}: {a.Mal} mal\n     {a.Wo}");
    }
}
