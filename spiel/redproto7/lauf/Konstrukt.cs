using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Leiten;

namespace Red5F;

/// <summary>Bilanzstellen, die kein Lauf erreicht hat: Lage herstellen, Stelle direkt rufen, nachzählen.</summary>
public static class Konstrukt
{
    const BindingFlags I = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    static void Sag(string was, bool ok, string wie) => Console.WriteLine($"{(ok ? "stimmt" : "ABWEICHUNG")}\t{was}\t{wie}");
    public static int Lauf()
    {
        // Expedition am ersten Tag
        var fertig = new HashSet<string>();
        for (int nr = 0; nr < 40 && fertig.Count < 6; nr++)
        {
            try
            {
                Laeufe.Expedition(nr, (k, wo) =>
                {
                    if (wo != "expedition:start" || k.Expedition is not { } x) return;
                    var l = x.Lager[0]; var P = x.Plan; double bedarf = P.Bedarf.Sum(b => b.MaterialKg) * 1.5;
                    if (fertig.Add("ctor")) Sag("Expedition.ctor", Math.Abs(l.MaterialKg - bedarf) < 1e-6 && l.Rationen > 0 && l.Medizin >= 0 && x.Leute.Count == x.Leute.Select(p => p.Nummer).Distinct().Count(), $"Spiel {nr}: Material {l.MaterialKg:0.##} = 1,5 x Bedarf {bedarf:0.##}, Essen {l.Rationen:0.##} für {x.Leute.Count} Leute, Medizin {l.Medizin}, niemand doppelt");
                    double soll = P.Bedarf.Sum(b => b.Flaschen);
                    if (soll > 0 && fertig.Add("gipfel")) Sag("Expedition.Gipfelhoehe (Flaschen beim Anlegen)", l.Flaschen >= soll - 1e-9 && l.Flaschen <= soll * 2 + x.Leute.Count, $"Spiel {nr}: Bedarf {soll:0.##} Flaschen, gekauft {l.Flaschen:0.##}");
                    var vorher = new List<string>(); foreach (var r in new[] { Reserve.Knapp, Reserve.MitSpielraum, Reserve.Normal, Reserve.Knapp }) { x.SetzeReserve(r); vorher.Add($"{r} {l.Rationen:0.###}"); }
                    double knapp = l.Rationen; x.SetzeReserve(Reserve.MitSpielraum); x.SetzeReserve(Reserve.Knapp);
                    if (fertig.Add("reserve")) Sag("Expedition.SetzeReserve", Math.Abs(l.Rationen - knapp) < 1e-6 && l.Rationen > 0, $"Spiel {nr}: {string.Join(", ", vorher)}; hin und zurück bleibt {l.Rationen:0.###}");
                    double m0 = l.MaterialKg; l.GetType().GetProperty("MaterialKg", I)!.SetValue(l, 0.0); x.Nachfuellen(); double m1 = l.MaterialKg; x.Nachfuellen();
                    if (fertig.Add("nach")) Sag("Expedition.Nachfuellen", Math.Abs(m1 - bedarf) < 1e-6 && l.MaterialKg == m1, $"Spiel {nr}: 0 wird {m1:0.##}, zweimal bleibt {l.MaterialKg:0.##}");
                    var verl = x.GetType().GetMethod("Verliere", I)!; double rk = 1; double Ges() => l.MaterialKg + l.Rationen;
                    double e0 = l.Rationen, mm = l.MaterialKg; verl.Invoke(x, new object[] { 0.0 }); bool nichts = l.Rationen == e0 && l.MaterialKg == mm; verl.Invoke(x, new object[] { 30.0 }); double e1 = l.Rationen, m2 = l.MaterialKg; bool gleicherAnteil = Math.Abs(e1 / e0 - m2 / mm) < 1e-9; verl.Invoke(x, new object[] { 1e9 });
                    if (fertig.Add("verliere")) Sag("Expedition.Verliere", nichts && gleicherAnteil && l.Rationen == 0 && l.MaterialKg == 0, $"Spiel {nr}: 0 kg ändert nichts; 30 kg: Essen {e0:0.##} auf {e1:0.##}, Material {mm:0.##} auf {m2:0.##} (gleicher Anteil); alles weg: {l.Rationen:0.##} und {l.MaterialKg:0.##}");
                    // Einer geht heim, mit Essen genau für den Weg, mit weniger und mit null
                    foreach (double essen in new[] { 100.0, x.Gehtage, 1.0, 0.0 })
                    {
                        var wer = x.Leute.FirstOrDefault(p => p.Da && p.Wo == 0 && !p.M.Spieler); if (wer is null) break;
                        l.GetType().GetProperty("Rationen", I)!.SetValue(l, essen); var (ja, grund) = x.GehHeim(wer.Nummer, true);
                        Sag("Expedition.GehHeim", ja ? Math.Abs(l.Rationen - Math.Max(0, essen - x.Gehtage)) < 1e-9 && wer.Heim : l.Rationen == essen && !wer.Heim, $"Spiel {nr}: Essen {essen:0.##}, Weg {x.Gehtage:0.##} Tage: {(ja ? "geht" : "geht nicht (" + grund + ")")}, danach {l.Rationen:0.##}"); if (ja) fertig.Add("heim");
                    }
                    throw new OperationCanceledException();
                });
            }
            catch (Exception e) { var i = e; while (i.InnerException is not null) i = i.InnerException; if (i is not OperationCanceledException) Console.WriteLine($"Fehler {nr}: {i.GetType().Name} {i.Message}"); }
        }
        // Leere Flaschen wegwerfen
        var sa = new Sauerstoff(); var teile = (List<double>)typeof(Sauerstoff).GetField("_teile", I)!.GetValue(sa)!; teile.AddRange(new[] { 0.0, 1.5, 1e-12, 4.0, 1.0 }); sa.LeereWeg(); Sag("Sauerstoff.LeereWeg", teile.SequenceEqual(new[] { 1.5, 4.0, 1.0 }), "0, 1,5, fast 0, 4, 1 wird " + string.Join(", ", teile));
        // Auf der Tour einem anderen etwas geben
        int gegeben = 0, versuche = 0, schlecht = 0; string bsp = "";
        for (int nr = 0; nr < 200 && gegeben < 60; nr++)
        {
            try
            {
                Laeufe.Knoepfe(nr, null, (k, wo) =>
                {
                    if (wo != "knopf:am_berg" && !wo.EndsWith(":berg")) return; if (k.Bergtour is not { } t) return;
                    var alle = t.Gruppen.SelectMany(g => g.Leute).ToArray(); if (alle.Length < 2) return;
                    (double Kg, int Stueck) Z() => (alle.Sum(m => m.Geher.LastKg), alle.Sum(m => m.Geher.Ausstattung is { } a ? new[] { "seil", "steigeisen", "pickel", "eisgeraete", "helm", "felssicherung", "biwaksack", "schlafsack", "zelt", "kocher", "funk" }.Count(s => a.Hat(s)) : 0));
                    for (int von = 0; von < alle.Length && von < 4; von++) for (int teil = 0; teil < 8; teil++) for (int nach = 0; nach < alle.Length && nach < 4; nach++)
                    {
                        var v = Z(); var je = alle.Select(m => m.Geher.LastKg).ToArray(); k.Werte.Verschieben(von, teil, nach); var n = Z(); versuche++;
                        if (!je.SequenceEqual(alle.Select(m => m.Geher.LastKg))) { gegeben++; if (Math.Abs(v.Kg - n.Kg) > 1e-9 || v.Stueck != n.Stueck) { schlecht++; bsp = $"Spiel {nr}: {v.Kg:0.##} kg/{v.Stueck} Stück wird {n.Kg:0.##} kg/{n.Stueck}"; } }
                    }
                    throw new OperationCanceledException();
                });
            }
            catch (Exception e) { var i = e; while (i.InnerException is not null) i = i.InnerException; }
        }
        Sag("Spielwerte.GibWeiter", gegeben > 0 && schlecht == 0, $"{versuche} Versuche, {gegeben} mal ging etwas weiter, Gewicht und Stückzahl aller zusammen {(schlecht == 0 ? "gleich" : "ungleich " + bsp)}");
        // Anmarsch anlegen: Leute, Träger und Essen müssen genau so ankommen, auch mit null
        foreach (var (tr, ra, ti) in new[] { (150, 360.0, 0), (1, 1.0, 0), (0, 0.0, 0), (20, 40.0, 50) })
        {
            try
            {
                using var k = Laeufe.Neu(1); k.Betrete(MountainMaster.Tests.Ort.Eiger); k.BaueWelt(1963, 1); var weg = k.Marschregeln.Weg("Everest Süd", 1963)!; var l = MarschTests.Leute(k, 8); var m = k.BeginneAnmarsch(weg, l, l[0].Nummer, new DateOnly(1963, 2, 20), tr, ra, tiere: ti);
                Sag("Marsch.ctor", m.Leute.Count == l.Count && m.Leute.Select(p => p.Nummer).Distinct().Count() == l.Count && m.Traeger == tr && Math.Abs(m.Rationen - ra) < 1e-9 && m.Tiere <= tr, $"8 Leute, {tr} Träger, {ra} Essen, {ti} Tiere gewünscht: {m.Leute.Count} Leute, {m.Traeger} Träger, {m.Rationen} Essen, {m.Tiere} Tiere");
            }
            catch (Exception e) { var i = e; while (i.InnerException is not null) i = i.InnerException; Console.WriteLine($"nicht möglich\tMarsch.ctor\t{tr} Träger, {ra} Essen, {ti} Tiere: {i.Message}"); }
        }
        // Zelte neben der Linie merken und wieder einsetzen
        {
            int gut = 0, n = 0; string b2 = "";
            for (int nr = 0; nr < 40 && n < 5; nr++)
            {
                try
                {
                    Laeufe.Expedition(nr, (k, wo) =>
                    {
                        if (wo != "expedition:start" || k.Expedition is null || nr % 3 == 0) return;
                        var karte = (Expeditionskarte)typeof(Spielkern).GetMethod("Karte", I)!.Invoke(k, new object?[] { MountainMaster.Kern.Linien.Linie.Aus(k.Gelaende!.Route("ROUTE_JUNGFRAU_GUGGI_ROUTE")!).Weg(k.Gelaende!, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht), null, null, default((int, int, int)) })!;
                        var r = new Random(nr); var werte = new Dictionary<int, double>(); karte.Platzgefahr = f => werte.TryGetValue(f, out var w) ? w : werte[f] = r.NextDouble();
                        var z = karte.Zeltfelder; bool paare = z.Length % 2 == 0 && z.Where((_, i) => i % 2 == 0).Distinct().Count() == z.Length / 2;
                        karte.Zeltfelder = Array.Empty<int>(); bool leer = karte.Zeltfelder.Length == 0; karte.Zeltfelder = z; bool wieder = karte.Zeltfelder.SequenceEqual(z); karte.Platzgefahr = null!; bool weg = karte.Zeltfelder.Length == 0;
                        n++; if (paare && leer && wieder && weg) gut++; b2 = $"Spiel {nr}: {z.Length / 2} Zelte neben der Linie";
                        throw new OperationCanceledException();
                    });
                }
                catch (Exception e) { var i = e; while (i.InnerException is not null) i = i.InnerException; if (i is not OperationCanceledException) b2 = i.GetType().Name + " " + i.Message; }
            }
            Sag("Expeditionskarte.Platzgefahr und Zeltfelder", n > 0 && gut == n, $"{n} Karten, {gut} stimmen: je Stelle höchstens ein Zelt, leeren, wieder einsetzen, ohne Gefahrenwert keine. Zuletzt {b2}");
        }
        // Gäste in die Tour nehmen: wer aus der einen Seilschaft geht, ist in der anderen, keiner doppelt, keiner weg
        {
            int n = 0, gut = 0; string b3 = "";
            for (int nr = 0; nr < 400 && n < 20; nr++)
            {
                try
                {
                    Laeufe.Knoepfe(nr, null, (k, wo) =>
                    {
                        if (k.Bergtour is not { } t) return; var g = t.Gruppen.FirstOrDefault(x => x.Leute.Count >= 2 && x.Stand == Gruppenstand.Unterwegs && x.Stelle > 0); if (g is null) return;
                        var alle = t.Gruppen.SelectMany(x => x.Leute).Select(m => m.Nummer).OrderBy(x => x).ToArray();
                        var b = (Berggruppe)t.GetType().GetMethod("Spalte", I)!.Invoke(t, new object[] { g, new List<Mitglied> { g.Leute.Last() } })!; var gaeste = b.Leute.ToArray(); b.Leute.Clear();
                        t.GetType().GetMethod("NimmMit", I)!.Invoke(t, new object[] { g, gaeste, g.Fuehrer ?? g.Leute[0] });
                        var nach = t.Gruppen.SelectMany(x => x.Leute).Select(m => m.Nummer).OrderBy(x => x).ToArray(); n++; if (alle.SequenceEqual(nach)) gut++; b3 = $"Spiel {nr}: {alle.Length} vorher, {nach.Length} nachher";
                        throw new OperationCanceledException();
                    });
                }
                catch (Exception e) { var i = e; while (i.InnerException is not null) i = i.InnerException; if (i is not OperationCanceledException && b3 == "") b3 = i.GetType().Name + " " + i.Message; }
            }
            Sag("Bergtour.NimmMit", n > 0 && gut == n, $"{n} Lagen, {gut} mal dieselben Leute. {b3}");
        }
        Sag("Berggruppe.Zelt", new Berggruppe { Auf = null!, Ab = null!, Zelt = true }.Zelt && !new Berggruppe { Auf = null!, Ab = null!, Zelt = false }.Zelt, "Zelt beim Anlegen ja und nein kommt so an");
        return 0;
    }
}
