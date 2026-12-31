using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;

namespace Red5;

/// <summary>Der Routenwechsel so, wie ihn der Spieler klickt: Planung, Route ändern, Route wählen, packen, los. Danach zurück auf die alte.</summary>
public static class Klickwechsel
{
    private sealed class Fertig : Exception { }
    public static void Lauf(int ab, int zahl, bool leer)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); int spiele = 0, proben = 0, verlust = 0, versetzt = 0, tot = 0, totWeg = 0, neueFrist = 0, zurueck = 0, seiten = 0, exp = 0, leiter = 0, kann = 0, steht = 0;
        foreach (var (gegend, ziel) in leer ? new[] { ("massiv_06_eiger_moench_jungfrau", "") } : new[] { ("massiv_01_everest", "NORTH_COL"), ("massiv_06_eiger_moench_jungfrau", "") })
            for (int saat = ab; saat < ab + zahl && uhr.Elapsed.TotalSeconds < 500; saat++)
            {
                using var t = new Zwilling(saat, false); spiele++; bool drin = false; string zeile = null;
                t.Aufbau = () =>
                {
                    t.Klick("gegend"); t.Klick("nehmen", ("gegend", gegend), ("berg", ""));
                    for (int i = 0; i < 7 && t.Zustand["Stil"]?.ToString() != "0"; i++) t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
                    t.Klick("weiter"); t.Klick("team_wuerfeln");
                };
                t.Nach = z =>
                {
                    if (drin || z.Seite != Seitennamen.Expedition) return; var k = z.Kern; var x = k.Expedition;
                    seiten++; if (x is not null) { exp++; if (x.Lager.Skip(1).Any(l => l.Steht)) steht++; if (k.Werte.KannWechseln) kann++; }
                    if (leer && x is not null && (x.TagNr > 14 || x.Lager.Skip(1).Any(l => l.Steht))) throw new Fertig();
                    if (x is null || !k.Werte.KannWechseln || (leer ? x.TagNr < 4 || x.Lager.Skip(1).Any(l => l.Steht || l.Weg > 0 || l.MaterialKg + l.Rationen + l.Flaschen > 0) || x.Da.Any(l => l.Wo > 0) : !x.Lager.Skip(1).Any(l => l.Steht && l.Rationen + l.MaterialKg > 0))) return;
                    drin = true;
                    string Stand() { var s = Summen.Zaehle(k); var y = k.Expedition; return $"{y.Heute:dd.MM.yyyy}, Tage übrig {y.TageUebrig} von {y.Frist}, stehende Lager {y.Lager.Skip(1).Count(l => l.Steht)}, Essen {s.Essen:0.0}, Flaschen {s.Flaschen:0.0}, Material {s.Material:0} kg, Tag {y.TagNr}, Basislager Feld {y.Lager[0].Feld}"; }
                    bool Geh(string id)
                    {
                        z.Klick("seite", ("id", Seitennamen.Planung)); z.Klick("aendern", ("id", "route"));
                        if (z.Seite != Seitennamen.Route || !z.Werte["routen"]!.AsArray().Any(r => r!["id"]!.GetValue<string>() == id)) return false;
                        z.Klick("waehlen", ("id", id)); if (Environment.GetEnvironmentVariable("KW") is not null) Console.WriteLine($"   gewählt {id}: {z.Seite} {string.Join(",", z.Werte.Select(p => p.Key))}"); if (z.Werte["planen"]?.GetValue<string>() is "") return false; z.Klick("planen");
                        if (z.Seite == Seitennamen.Packliste) z.Klick("los");
                        return k.Werte.GeplanteRoute == id;
                    }
                    int totNr = 0;
                    if (leer && x.Da.FirstOrDefault(l => !l.M.Spieler && l.M.Lebt && !l.Hochtraeger) is { } opfer) { totNr = opfer.Nummer; Wechsel.Toete(opfer.M.Koerper, new()); }
                    string alt = k.Werte.GeplanteRoute; string vor = Stand(); double essenVor = Summen.Zaehle(k).Essen, matVor = Summen.Zaehle(k).Material; int frueh = x.TageUebrig; var tagVor = x.Heute;
                    z.Klick("seite", ("id", Seitennamen.Planung)); z.Klick("aendern", ("id", "route"));
                    var liste = z.Seite == Seitennamen.Route ? z.Werte["routen"]!.AsArray().Select(r => r!["id"]!.GetValue<string>()).Where(i => i != alt).ToList() : new();
                    z.Klick("zurueck");
                    var neu = liste.FirstOrDefault(i => ziel.Length > 0 && i.Contains(ziel)) ?? liste.FirstOrDefault(); if (neu is null || alt.Length == 0) throw new Fertig();
                    if (!Geh(neu)) { zeile = $"Saat {saat}: {neu} ließ sich nicht nehmen (Seite {z.Seite})"; throw new Fertig(); }
                    var g = k.Gelaende!; var y2 = k.Expedition; double abstand = 0;
                    var q = g.Route(neu); if (q is not null) abstand = Math.Sqrt(Math.Pow(g.X[y2.Lager[0].Feld] - g.X[q.Felder[0]], 2) + Math.Pow(g.Y[y2.Lager[0].Feld] - g.Y[q.Felder[0]], 2));
                    if (abstand > 500) versetzt++;
                    string mitte = Stand();
                    if (!Geh(alt)) { zeile = $"Saat {saat}: zurück auf {alt} ging nicht (Seite {z.Seite})"; throw new Fertig(); }
                    proben++; var n = Summen.Zaehle(k); if (totNr > 0) { tot++; if (!k.Expedition.Leute.Any(l => l.Nummer == totNr)) totWeg++; } if (k.Expedition.TageUebrig > frueh) neueFrist++; if (k.Expedition.Heute < tagVor) zurueck++; if (essenVor - n.Essen > .01 || matVor - n.Material > .01) verlust++;
                    zeile = $"Saat {saat} {alt} -> {neu} -> zurück\n    vorher:  {vor}\n    dazwischen (neue Route beginnt {abstand:0} m neben dem Basislager): {mitte}\n    nachher: {Stand()}";
                    throw new Fertig();
                };
                try { t.Spiele(); } catch (Fertig) { } catch (Exception ex) { zeile = $"Saat {saat}: {ex.GetType().Name} {ex.Message}\n{string.Join("\n", ex.StackTrace!.Split('\n').Take(6))}"; }
                if (zeile is not null) Console.WriteLine(zeile);
            }
        Console.WriteLine($"{spiele} Spiele, {proben} mal hin und zurück geklickt, {verlust} mit Verlust, {versetzt} mal neue Route mehr als 500 m neben dem Basislager, {neueFrist} mal danach mehr Tage übrig als vorher, {zurueck} mal Kalender zurück");
        Console.WriteLine($"Vorher gestorbener Begleiter: {tot} Proben, {totWeg} mal danach nicht mehr in der Expedition");
        Console.WriteLine($"Expeditionsseite {seiten}, davon Expedition {exp}, mit stehendem Lager {steht}, Wechsel möglich {kann}");
    }
}
